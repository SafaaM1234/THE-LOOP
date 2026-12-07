using UnityEngine;

public sealed class ExitKeyPickup : MonoBehaviour, IInteractable
{
    public string Prompt => "Ramasser ExitKey";
    public void Interact(Interactor interactor) { interactor.Inventory.Add("ExitKey"); gameObject.SetActive(false); }
}
