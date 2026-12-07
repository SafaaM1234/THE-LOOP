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

    protected virtual void Awake()
    {
        if (!viewCamera) viewCamera = GetComponentInChildren<Camera>();
        Inventory = GetComponent<Inventory>() ?? gameObject.AddComponent<Inventory>();
        Inventory.ItemAdded += OnItemAdded;
        if (!viewCamera) Debug.LogError("Interactor requires a camera on the Player or its children.", this);
    }

    protected virtual void Update()
    {
        if (!ControlsEnabled || !viewCamera) return;
        IInteractable target = null;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, reach))
        {
            MonoBehaviour[] behaviours = hit.collider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
                if (behaviour is IInteractable interactable) { target = interactable; break; }
        }
        if (promptText) promptText.text = Time.time < announcementUntil ? announcement : target == null ? "" : target.Prompt + " [E]";
        if (target != null && Input.GetKeyDown(KeyCode.E)) target.Interact(this);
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
