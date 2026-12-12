using System.Collections;
using UnityEngine;

public sealed class ClosetInteractable : MonoBehaviour, IInteractable
{
    [Header("Puzzle Lock")]
    [SerializeField] bool requiresSmallKey = true;
    [SerializeField] string requiredItemId = "SmallKey";

    [Header("Cupboard Drawer")]
    [SerializeField] Transform movingPart;
    [SerializeField] Vector3 localOpenOffset = new Vector3(0.38f, 0f, 0f);
    [SerializeField, Min(0.05f)] float animationDuration = 0.8f;
    [SerializeField] GameObject revealedClue;

    [Header("Audio")]
    [SerializeField] AudioClip drawerSound;

    InteractionState state = InteractionState.Closed;
    Vector3 closedLocalPosition;
    Coroutine doorAnimation;
    AudioSource audioSource;
    bool unlocked;

    public bool IsOpen => state == InteractionState.Open;

    public string Prompt
    {
        get
        {
            if (state == InteractionState.Open) return "Press E to close cupboard";
            if (state == InteractionState.Opening || state == InteractionState.Closing) return "";
            return "Press E to open cupboard";
        }
    }

    void Awake()
    {
        if (!movingPart) movingPart = transform;
        closedLocalPosition = movingPart.localPosition;
        audioSource = GetComponent<AudioSource>();

        if (!revealedClue) revealedClue = FindClue();
        if (revealedClue) revealedClue.SetActive(false);

        if (!GetComponentInChildren<Collider>(true))
            Debug.LogError("ClosetInteractable requires a collider on the cupboard panel or a child.", this);
        if (animationDuration <= 0f) animationDuration = 0.8f;
    }

    public void Interact(Interactor interactor)
    {
        if (!interactor || !interactor.Inventory || doorAnimation != null) return;

        if (state == InteractionState.Open)
        {
            doorAnimation = StartCoroutine(AnimateDrawer(false, null, false));
            return;
        }

        bool consumeSmallKey = requiresSmallKey && !unlocked;
        if (consumeSmallKey && !interactor.Inventory.Has(requiredItemId))
        {
            NotificationUI.Show("LOCKED", "You need the small key!");
            return;
        }

        doorAnimation = StartCoroutine(AnimateDrawer(true, interactor.Inventory, consumeSmallKey));
    }

    IEnumerator AnimateDrawer(bool open, Inventory inventory, bool consumeSmallKey)
    {
        state = open ? InteractionState.Opening : InteractionState.Closing;
        if (audioSource && drawerSound) audioSource.PlayOneShot(drawerSound);

        Vector3 startPosition = movingPart.localPosition;
        Vector3 targetPosition = open ? closedLocalPosition + localOpenOffset : closedLocalPosition;

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / animationDuration));
            movingPart.localPosition = Vector3.Lerp(startPosition, targetPosition, progress);
            yield return null;
        }

        movingPart.localPosition = targetPosition;
        state = open ? InteractionState.Open : InteractionState.Closed;
        if (revealedClue) revealedClue.SetActive(open);
        if (open)
        {
            if (consumeSmallKey && inventory && inventory.Consume(requiredItemId))
                unlocked = true;

            CodeRevealPanel.Show("4271");
        }
        doorAnimation = null;
    }

    GameObject FindClue()
    {
        Transform[] children = GetComponentsInChildren<Transform>(true);
        foreach (Transform child in children)
        {
            if (child != transform && child.name.IndexOf("4271", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return child.gameObject;
        }
        return null;
    }
}
