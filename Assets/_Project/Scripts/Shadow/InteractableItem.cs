using UnityEngine;

public sealed class InteractableItem : MonoBehaviour, IInteractable
{
    [SerializeField] string itemId = "SmallKey";
    bool collected;
    bool referencesValid = true;

    void Awake()
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            Debug.LogError("InteractableItem requires a non-empty Item ID.", this);
            referencesValid = false;
        }
        if (!GetComponentInChildren<Collider>(true))
        {
            Debug.LogError("InteractableItem requires a collider on itself or a child for the Interactor raycast.", this);
            referencesValid = false;
        }
    }

    public string Prompt => itemId == "ExitKey" ? "Press E to take exit key" : "Press E to take key";

    public void Interact(Interactor interactor)
    {
        if (!referencesValid || collected || !isActiveAndEnabled) return;
        if (!interactor || !interactor.Inventory)
        {
            Debug.LogError("InteractableItem needs an Interactor with an Inventory.", this);
            return;
        }
        if (!interactor.Inventory.Add(itemId)) return;
        collected = true;
        if (itemId == "SmallKey")
            NotificationUI.Show("KEY FOUND!", "You found a mysterious key.");
        else if (itemId == "ExitKey")
            NotificationUI.Show("EXIT KEY FOUND!", "You found the key to the exit.");

        Destroy(gameObject);
    }
}
