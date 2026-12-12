using System.Collections;
using UnityEngine;

public sealed class ExitDoor : MonoBehaviour, IInteractable
{
    [Header("Door References")]
    [SerializeField] Transform movingDoor;
    [SerializeField] RoomTransition transitionOnOpen;

    [Header("Door Animation")]
    [SerializeField] Vector3 openRotation = new Vector3(0f, 90f, 0f);
    [SerializeField, Min(0.05f)] float animationDuration = 0.8f;

    InteractionState state = InteractionState.Locked;
    Quaternion closedLocalRotation;
    Inventory playerInventory;
    bool hasLoggedKeyState;
    bool lastLoggedHasExitKey;

    public bool IsOpen => state == InteractionState.Open;

    public string Prompt
    {
        get
        {
            if (state == InteractionState.Opening || state == InteractionState.Open)
                return string.Empty;

            bool hasExitKey = HasExitKey;
            if (!hasLoggedKeyState || hasExitKey != lastLoggedHasExitKey)
            {
                Debug.Log($"[ExitDoor] Inventory ExitKey check: {hasExitKey}.", this);
                hasLoggedKeyState = true;
                lastLoggedHasExitKey = hasExitKey;
            }

            return hasExitKey ? "Press E to open the door" : "The door is locked";
        }
    }

    void Awake()
    {
        if (!movingDoor) movingDoor = transform;
        closedLocalRotation = movingDoor.localRotation;
        Collider doorCollider = GetComponent<Collider>();
        int doorLayer = gameObject.layer;
        bool layerInRaycastMask = (Physics.DefaultRaycastLayers & (1 << doorLayer)) != 0;
        Debug.Log($"[ExitDoor] Attached to '{gameObject.name}', moving part='{movingDoor.name}', " +
                  $"collider={(doorCollider ? doorCollider.GetType().Name : "<none>")}, " +
                  $"enabled={(doorCollider && doorCollider.enabled)}, trigger={(doorCollider && doorCollider.isTrigger)}, " +
                  $"layer='{LayerMask.LayerToName(doorLayer)}', in Interactor mask={layerInRaycastMask}.", this);
        if (!transitionOnOpen)
            Debug.LogError("ExitDoor requires a RoomTransition reference to the Watcher scene.", this);
    }

    public void Interact(Interactor interactor)
    {
        Debug.Log($"[ExitDoor] Interact called; state={state}, interactor={(interactor ? interactor.name : "<null>")}.", this);
        if (!interactor || !interactor.Inventory || state != InteractionState.Locked)
            return;

        playerInventory = interactor.Inventory;
        bool hasExitKey = playerInventory.Has(Inventory.ExitKeyId);
        Debug.Log($"[ExitDoor] Inventory.Has(\"{Inventory.ExitKeyId}\") returned {hasExitKey}.", this);
        if (!hasExitKey)
        {
            NotificationUI.Show("LOCKED", "The door is locked. Find the Exit Key.");
            return;
        }

        state = InteractionState.Opening;
        StartCoroutine(OpenDoor());
    }

    bool HasExitKey
    {
        get
        {
            if (!playerInventory)
                playerInventory = FindFirstObjectByType<Inventory>();
            return playerInventory && playerInventory.Has(Inventory.ExitKeyId);
        }
    }

    IEnumerator OpenDoor()
    {
        Quaternion targetLocalRotation = closedLocalRotation * Quaternion.Euler(openRotation);
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / animationDuration));
            movingDoor.localRotation = Quaternion.Slerp(closedLocalRotation, targetLocalRotation, progress);
            yield return null;
        }

        movingDoor.localRotation = targetLocalRotation;
        state = InteractionState.Open;

        if (transitionOnOpen)
        {
            Debug.Log("[ExitDoor] Fully open; requesting the configured Watcher transition.", this);
            transitionOnOpen.TransitionAfterDoorOpened(this);
        }
    }
}
