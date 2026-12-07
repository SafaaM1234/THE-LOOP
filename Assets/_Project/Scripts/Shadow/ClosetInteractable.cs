using System.Collections;
using UnityEngine;

public sealed class ClosetInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] Transform visualDoor;
    [SerializeField] Vector3 openedEulerOffset = new Vector3(0, 90, 0);
    InteractionState state = InteractionState.Locked;
    public bool IsOpen => state == InteractionState.Open;
    public string Prompt => state == InteractionState.Locked ? "Déverrouiller le placard" : state == InteractionState.Open ? "Placard ouvert" : "Ouverture du placard";
    Quaternion closedRotation;
    void Awake()
    {
        if (visualDoor) closedRotation = visualDoor.localRotation;
        if (!GetComponentInChildren<Collider>(true)) Debug.LogError("ClosetInteractable needs a collider on itself or a child.", this);
    }
    public void Interact(Interactor interactor)
    {
        if (!interactor || !interactor.Inventory)
        {
            Debug.LogError("ClosetInteractable needs an Interactor with an Inventory.", this);
            return;
        }

        if (state == InteractionState.Locked)
        {
            if (!interactor.Inventory.Has("SmallKey")) { Debug.Log("Il faut la SmallKey."); return; }
            state = InteractionState.Closed;
        }
        if (state == InteractionState.Closed)
        {
            if (visualDoor) StartCoroutine(Open());
            else state = InteractionState.Open; // The supplied closet is one merged mesh; key unlocks access without rotating the whole cabinet.
        }
    }
    IEnumerator Open()
    {
        state = InteractionState.Opening;
        Quaternion target = closedRotation * Quaternion.Euler(openedEulerOffset);
        float t = 0;
        while (t < 1f) { t += Time.deltaTime; visualDoor.localRotation = Quaternion.Slerp(closedRotation, target, t); yield return null; }
        visualDoor.localRotation = target; state = InteractionState.Open;
    }
}
