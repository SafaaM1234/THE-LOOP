using UnityEngine;

public class PlayerInteraction : Interactor
{
    public bool IsLocked { get; private set; }

    public void Lock()
    {
        IsLocked = true;
        enabled = false; // stops Interactor.Update, so E is no longer read
    }

    public void Unlock()
    {
        IsLocked = false;
        enabled = true;
    }
}