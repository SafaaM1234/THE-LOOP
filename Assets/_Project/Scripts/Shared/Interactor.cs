using TMPro;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] Camera viewCamera;
    [SerializeField] TMP_Text promptText;
    [SerializeField] float reach = 2.5f;
    public Inventory Inventory { get; private set; }
    public bool ControlsEnabled { get; private set; } = true;
    string announcement;
    float announcementUntil;
    Collider lastLoggedCollider;
    IInteractable lastLoggedTarget;
    bool hasLoggedRaycastState;

    protected virtual void Awake()
    {
        if (!viewCamera) viewCamera = GetComponentInChildren<Camera>();
        Inventory = GetComponent<Inventory>() ?? gameObject.AddComponent<Inventory>();
        Inventory.ItemAdded += OnItemAdded;
        if (!viewCamera) Debug.LogError("Interactor requires a camera on the Player or its children.", this);
    }

    protected virtual void Update()
    {
        if (!ControlsEnabled || !viewCamera)
        {
            if (Input.GetKeyDown(KeyCode.E))
                Debug.Log($"[Interactor] E pressed but interaction is unavailable. ControlsEnabled={ControlsEnabled}, hasViewCamera={(bool)viewCamera}.", this);
            return;
        }
        IInteractable target = null;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit,
                            reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            MonoBehaviour[] behaviours = hit.collider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
                if (behaviour && behaviour.isActiveAndEnabled && behaviour is IInteractable interactable)
                { target = interactable; break; }
        }

        if (!hasLoggedRaycastState || hit.collider != lastLoggedCollider || target != lastLoggedTarget)
        {
            string hitName = hit.collider ? hit.collider.name : "<nothing>";
            string layerName = hit.collider ? LayerMask.LayerToName(hit.collider.gameObject.layer) : "n/a";
            bool layerInRaycastMask = hit.collider &&
                (Physics.DefaultRaycastLayers & (1 << hit.collider.gameObject.layer)) != 0;
            string targetName = target is MonoBehaviour targetBehaviour
                ? $"{targetBehaviour.GetType().Name} on '{targetBehaviour.gameObject.name}'"
                : "<no IInteractable on the hit object or its parents>";
            string promptState = promptText
                ? $"Prompt='{target?.Prompt ?? ""}', textObjectActive={promptText.gameObject.activeInHierarchy}, textEnabled={promptText.enabled}"
                : "PromptText=<unassigned>";

            Debug.Log($"[Interactor] Ray hit '{hitName}' (layer='{layerName}', inMask={layerInRaycastMask}, " +
                      $"trigger={(hit.collider && hit.collider.isTrigger)}, " +
                      $"colliderEnabled={(!hit.collider || hit.collider.enabled)}); detected {targetName}. {promptState}", this);

            lastLoggedCollider = hit.collider;
            lastLoggedTarget = target;
            hasLoggedRaycastState = true;
        }

        if (promptText)
        {
            string targetPrompt = target == null ? "" : target.Prompt;
            if (!string.IsNullOrEmpty(targetPrompt) && !targetPrompt.StartsWith("Press E", System.StringComparison.OrdinalIgnoreCase))
                targetPrompt += " [E]";
            promptText.text = Time.time < announcementUntil ? announcement : targetPrompt;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            string targetName = target is MonoBehaviour targetBehaviour
                ? $"{targetBehaviour.GetType().Name} on '{targetBehaviour.gameObject.name}'"
                : "<no interactable target>";
            Debug.Log($"[Interactor] E pressed; ControlsEnabled={ControlsEnabled}; target={targetName}.", this);
            if (target != null)
                target.Interact(this);
        }
    }

    void OnItemAdded(string itemId, int amount)
    {
        announcement = $"Objet obtenu : {itemId}";
        announcementUntil = Time.time + 2f;
    }

    public void SetControls(bool enabled)
    {
        ControlsEnabled = enabled;
        PlayerMovement movement = GetComponent<PlayerMovement>();
        PlayerLook look = GetComponentInChildren<PlayerLook>();
        if (movement) movement.enabled = enabled;
        if (look) look.enabled = enabled;
        if (enabled) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        else { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }
}
