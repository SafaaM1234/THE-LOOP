using System.Collections;
using UnityEngine;

public sealed class DrawerInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] Transform movingPart;
    [SerializeField] Vector3 localOpenOffset = new Vector3(0, 0, -0.35f);
    [SerializeField] float duration = 0.5f;
    [SerializeField] bool containsSmallKey;
    [SerializeField] GameObject containedKeyVisual;
    [SerializeField] GameObject revealedContent;
    [SerializeField] bool requiresCloset;
    [SerializeField] ClosetInteractable requiredCloset;
    InteractionState state = InteractionState.Closed;
    Vector3 closedPosition;
    bool referencesValid = true;

    void Awake()
    {
        if (!movingPart) movingPart = transform;
        closedPosition = movingPart.localPosition;

        if (containsSmallKey && !containedKeyVisual)
        {
            Debug.LogError("DrawerInteractable is set to contain SmallKey but has no Contained Key Visual reference.", this);
            referencesValid = false;
        }
        if (requiresCloset && !requiredCloset)
        {
            Debug.LogError("This locked drawer requires a ClosetInteractable reference.", this);
            referencesValid = false;
        }
        if (duration <= 0f)
        {
            Debug.LogError("DrawerInteractable Duration must be greater than zero.", this);
            referencesValid = false;
        }

        if (containsSmallKey && containedKeyVisual) containedKeyVisual.SetActive(false);
        if (revealedContent) revealedContent.SetActive(false);
    }

    public string Prompt
    {
        get
        {
            if (requiresCloset && requiredCloset && !requiredCloset.IsOpen)
                return requiredCloset.Prompt;
            return state == InteractionState.Open ? "Fermer le tiroir" : "Ouvrir le tiroir";
        }
    }

    public void Interact(Interactor interactor)
    {
        if (!referencesValid) return;

        if (requiresCloset && requiredCloset && !requiredCloset.IsOpen)
        {
            requiredCloset.Interact(interactor);
            return;
        }

        if (state == InteractionState.Open) { StartCoroutine(Animate(false)); return; }
        if (state != InteractionState.Closed) return;
        StartCoroutine(Animate(true));
    }
    IEnumerator Animate(bool open)
    {
        state = InteractionState.Opening;
        Vector3 from = movingPart.localPosition, to = open ? closedPosition + localOpenOffset : closedPosition;
        float t = 0;
        while (t < duration) { t += Time.deltaTime; movingPart.localPosition = Vector3.Lerp(from, to, t / duration); yield return null; }
        movingPart.localPosition = to; state = open ? InteractionState.Open : InteractionState.Closed;
        if (open && containsSmallKey)
        {
            containsSmallKey = false;
            if (containedKeyVisual) containedKeyVisual.SetActive(true);
        }
        if (revealedContent) revealedContent.SetActive(open);
    }
}
