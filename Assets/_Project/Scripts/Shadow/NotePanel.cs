using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NotePanel : MonoBehaviour
{
    [SerializeField] GameObject window;
    [SerializeField] Image noteImage;
    [SerializeField] TMP_Text noteText;
    [SerializeField] Button closeButton;
    [TextArea(3, 8)] [SerializeField] string contents = "Code du coffre : 4 2 7 1";
    Interactor reader;
    void Awake()
    {
        if (!window || !noteImage || !noteText || !closeButton) { Debug.LogError("NotePanel requires Window, Note Image, Note Text and Close Button references.", this); return; }
        noteText.text = contents; window.SetActive(false); closeButton.onClick.AddListener(Close);
    }
    public void Show(Interactor interactor)
    {
        if (!window || !noteImage || !noteText || !closeButton) return;
        reader = interactor; window.SetActive(true); reader.SetControls(false);
    }
    void Update() { if (window && window.activeSelf && Input.GetKeyDown(KeyCode.Escape)) Close(); }
    public void Close() { if (!window) return; window.SetActive(false); if (reader) reader.SetControls(true); reader = null; }
}
