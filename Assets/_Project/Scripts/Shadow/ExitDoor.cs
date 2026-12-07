using System.Collections;
using UnityEngine;

public sealed class ExitDoor : MonoBehaviour, IInteractable
{
    [SerializeField] Transform movingDoor;
    [SerializeField] RoomTransition transitionOnOpen;
    [SerializeField] Vector3 openRotation = new Vector3(0, 90, 0);
    Quaternion closed;
    InteractionState state = InteractionState.Locked;
    public bool IsOpen => state == InteractionState.Open;

    void Awake()
    {
        if (!movingDoor) movingDoor = transform;
        closed = movingDoor.localRotation;
        if (!transitionOnOpen) Debug.LogError("ExitDoor requires a RoomTransition reference; assign the transition to Watcher.", this);
    }
    public string Prompt => "Ouvrir la porte de sortie";
    public void Interact(Interactor interactor)
    {
        if (state == InteractionState.Locked && !interactor.Inventory.Consume("ExitKey")) { Debug.Log("Il faut ExitKey."); return; }
        if (state == InteractionState.Locked || state == InteractionState.Closed) StartCoroutine(Open());
    }
    IEnumerator Open()
    {
        state = InteractionState.Opening; Quaternion target = closed * Quaternion.Euler(openRotation); float t = 0;
        while (t < 1f) { t += Time.deltaTime; movingDoor.localRotation = Quaternion.Slerp(closed, target, t); yield return null; }
        movingDoor.localRotation = target; state = InteractionState.Open;
        if (transitionOnOpen) transitionOnOpen.TransitionAfterDoorOpened(this);
    }
}
