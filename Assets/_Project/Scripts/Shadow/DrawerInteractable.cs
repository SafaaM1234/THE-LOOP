using System.Collections;
using UnityEngine;

public sealed class DrawerInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] Transform movingPart;
    [SerializeField] Vector3 localOpenOffset = new Vector3(0f, 0f, -0.35f);
    [SerializeField, Min(0.05f)] float duration = 0.5f;
    [SerializeField] bool containsSmallKey;
    [SerializeField] GameObject containedKeyVisual;
    [SerializeField] GameObject revealedContent;
    [SerializeField] bool requiresCloset;
    [SerializeField] ClosetInteractable requiredCloset;

    InteractionState state = InteractionState.Closed;
    Vector3 closedPosition;
    Coroutine runningAnimation;
    bool referencesValid = true;

    public string Prompt
    {
        get
        {
            if (requiresCloset && requiredCloset && !requiredCloset.IsOpen)
                return "Open cupboard";
            if (state == InteractionState.Open && containsSmallKey && containedKeyVisual)
                return "Press E to take the key";
            return state == InteractionState.Open ? "Press E to close drawer" : "Press E to open drawer";
        }
    }

    void Awake()
    {
        if (!movingPart) movingPart = transform;
        closedPosition = movingPart.localPosition;

        if (containsSmallKey && !containedKeyVisual)
        {
            Debug.LogError("DrawerInteractable contains SmallKey but has no key visual reference.", this);
            referencesValid = false;
        }
        if (requiresCloset && !requiredCloset)
        {
            Debug.LogError("DrawerInteractable requires a ClosetInteractable reference.", this);
            referencesValid = false;
        }
        if (duration <= 0f)
        {
            Debug.LogError("DrawerInteractable duration must be greater than zero.", this);
            referencesValid = false;
        }

        if (containsSmallKey && containedKeyVisual) containedKeyVisual.SetActive(false);
        if (revealedContent) revealedContent.SetActive(false);
    }

    public void Interact(Interactor interactor)
    {
        if (!referencesValid || runningAnimation != null) return;
        if (requiresCloset && requiredCloset && !requiredCloset.IsOpen)
        {
            requiredCloset.Interact(interactor);
            return;
        }

        if (state == InteractionState.Open && containsSmallKey && containedKeyVisual)
        {
            InteractableItem key = containedKeyVisual.GetComponentInChildren<InteractableItem>(true);
            if (key && interactor && interactor.Inventory)
            {
                int countBefore = interactor.Inventory.Items.TryGetValue(Inventory.SmallKeyId, out int count)
                    ? count
                    : 0;
                key.Interact(interactor);
                int countAfter = interactor.Inventory.Items.TryGetValue(Inventory.SmallKeyId, out count)
                    ? count
                    : 0;
                if (countAfter > countBefore)
                {
                    containsSmallKey = false;
                    containedKeyVisual.SetActive(false);
                }
            }
            return;
        }

        bool open = state != InteractionState.Open;
        runningAnimation = StartCoroutine(Animate(open));
    }

    IEnumerator Animate(bool open)
    {
        state = InteractionState.Opening;
        Vector3 from = movingPart.localPosition;
        Vector3 to = open ? closedPosition + localOpenOffset : closedPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            movingPart.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        movingPart.localPosition = to;
        state = open ? InteractionState.Open : InteractionState.Closed;
        if (open)
        {
            if (containsSmallKey && containedKeyVisual) containedKeyVisual.SetActive(true);
            if (revealedContent) revealedContent.SetActive(true);
        }
        else if (revealedContent)
        {
            revealedContent.SetActive(false);
        }
        runningAnimation = null;
    }

    public void ConfigureKey(GameObject keyVisual)
    {
        containedKeyVisual = keyVisual;
        containsSmallKey = keyVisual != null;
        if (containedKeyVisual) containedKeyVisual.SetActive(false);
    }
}
