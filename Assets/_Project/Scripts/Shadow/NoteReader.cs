using UnityEngine;

public sealed class NoteReader : MonoBehaviour, IInteractable
{
    [SerializeField] ClosetInteractable closet;

    void Awake()
    {
        if (!closet) closet = GetComponentInParent<ClosetInteractable>();
        if (!GetComponentInChildren<Collider>(true))
        {
            var box = gameObject.AddComponent<BoxCollider>();
            Renderer visual = GetComponent<Renderer>();
            if (visual)
            {
                Vector3 scale = transform.lossyScale;
                Bounds bounds = visual.bounds;
                box.center = transform.InverseTransformPoint(bounds.center);
                box.size = new Vector3(
                    scale.x == 0f ? 0.1f : Mathf.Max(0.1f, bounds.size.x / Mathf.Abs(scale.x)),
                    scale.y == 0f ? 0.1f : Mathf.Max(0.1f, bounds.size.y / Mathf.Abs(scale.y)),
                    scale.z == 0f ? 0.1f : Mathf.Max(0.1f, bounds.size.z / Mathf.Abs(scale.z)));
            }
        }
    }

    public string Prompt => closet && closet.IsOpen ? "Press E to read the note" : "";

    public void Interact(Interactor interactor)
    {
        if (interactor && closet && closet.IsOpen)
            NotificationUI.Show("CODE FOUND", "The code is 4271.", label: "PUZZLE CLUE");
    }
}
