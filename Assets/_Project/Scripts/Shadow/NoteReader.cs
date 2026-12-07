using UnityEngine;

public sealed class NoteReader : MonoBehaviour, IInteractable
{
    [SerializeField] NotePanel panel;
    [SerializeField] ClosetInteractable closet;
    bool referencesValid = true;

    public string Prompt => "Read Note";

    void Awake()
    {
        if (!panel)
        {
            Debug.LogError("NoteReader requires a NotePanel reference.", this);
            referencesValid = false;
        }
        if (!closet)
        {
            Debug.LogError("NoteReader requires a ClosetInteractable reference so the clue stays locked until the closet is opened.", this);
            referencesValid = false;
        }
    }

    public void Interact(Interactor interactor)
    {
        if (!referencesValid || !interactor) return;
        if (!closet.IsOpen) return;
        panel.Show(interactor);
    }
}
