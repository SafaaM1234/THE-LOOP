using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class KeypadUI : MonoBehaviour
{
    public event Action<int> DigitPressed;
    public event Action ClearPressed;
    public event Action CloseRequested;

    const int SlotCount = 4;

    static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.6f);
    static readonly Color PanelColor    = new Color(0.04f, 0.04f, 0.06f, 0.97f);
    static readonly Color SlotColor     = new Color(0.1f, 0.1f, 0.13f, 1f);
    static readonly Color ButtonColor   = new Color(0.15f, 0.15f, 0.19f, 1f);
    static readonly Color DangerColor   = new Color(0.35f, 0.1f, 0.1f, 1f);
    static readonly Color NeutralColor  = new Color(0.22f, 0.22f, 0.26f, 1f);
    static readonly Color AccentColor   = new Color(0.80f, 0.68f, 0.45f, 1f);
    static readonly Color TextColor     = Color.white;

    GameObject canvasObject;
    readonly TextMeshProUGUI[] slotLabels = new TextMeshProUGUI[SlotCount];
    TextMeshProUGUI messageLabel;

    public bool IsOpen => canvasObject != null && canvasObject.activeSelf;

    void Awake()
    {
        EnsureEventSystem();
        BuildUI();
        Hide();
    }

    void OnDestroy()
    {
        if (canvasObject != null) Destroy(canvasObject);
    }

    void Update()
    {
        if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseRequested?.Invoke();
    }

    public void Show() => canvasObject.SetActive(true);
    public void Hide() => canvasObject.SetActive(false);

    public void SetDigits(string digits)
    {
        for (int i = 0; i < SlotCount; i++)
            slotLabels[i].text = i < digits.Length ? digits[i].ToString() : "";
    }

    public void ShowMessage(string text, Color color)
    {
        messageLabel.text = text;
        messageLabel.color = color;
    }

    public void ClearMessage() => messageLabel.text = "";

    void BuildUI()
    {
        canvasObject = new GameObject("KeypadCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Full-screen dim backdrop (also blocks clicks behind the panel)
        Image backdrop = CreateImage("Backdrop", canvasObject.transform, BackdropColor);
        Stretch(backdrop.rectTransform);

        // Centered dark panel
        Image panel = CreateImage("Panel", backdrop.transform, PanelColor);
        RectTransform panelRect = panel.rectTransform;
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(540f, 900f);

        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(40, 40, 40, 40);
        layout.spacing = 24f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        // Title
        TextMeshProUGUI title = CreateText("Title", panel.transform, "ENTER THE CODE", 48f, AccentColor, FontStyles.Bold);
        SetPreferredHeight(title.gameObject, 70f);

        // Four digit slots
        GameObject slotRow = CreateEmptyChild("Slots", panel.transform);
        SetPreferredHeight(slotRow, 120f);
        var row = slotRow.AddComponent<HorizontalLayoutGroup>();
        row.spacing = 20f;
        row.childAlignment = TextAnchor.MiddleCenter;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = true;

        for (int i = 0; i < SlotCount; i++)
        {
            Image slot = CreateImage("Slot" + i, slotRow.transform, SlotColor);
            SetPreferredSize(slot.gameObject, 100f, 120f);
            slotLabels[i] = CreateText("Digit", slot.transform, "", 64f, TextColor, FontStyles.Bold);
            Stretch(slotLabels[i].rectTransform);
        }

        // Message line (errors)
        messageLabel = CreateText("Message", panel.transform, "", 30f, TextColor, FontStyles.Bold);
        SetPreferredHeight(messageLabel.gameObject, 50f);

        // Keys: 1 2 3 / 4 5 6 / 7 8 9 / Clear 0 Close
        GameObject keys = CreateEmptyChild("Keys", panel.transform);
        SetPreferredHeight(keys, 4 * 110f + 3 * 16f);
        var grid = keys.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(140f, 110f);
        grid.spacing = new Vector2(16f, 16f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        grid.childAlignment = TextAnchor.MiddleCenter;

        for (int n = 1; n <= 9; n++)
        {
            int digit = n; // local copy so each lambda captures its own value
            CreateButton(digit.ToString(), keys.transform, ButtonColor, () => DigitPressed?.Invoke(digit));
        }

        CreateButton("CLEAR", keys.transform, DangerColor, () => ClearPressed?.Invoke());
        CreateButton("0", keys.transform, ButtonColor, () => DigitPressed?.Invoke(0));
        CreateButton("CLOSE", keys.transform, NeutralColor, () => CloseRequested?.Invoke());
    }

    static Button CreateButton(string label, Transform parent, Color color, Action onClick)
    {
        Image image = CreateImage(label + "Button", parent, color);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = Color.Lerp(color, AccentColor, 0.5f);
        colors.colorMultiplier = 1f;
        button.colors = colors;

        button.onClick.AddListener(() => onClick());

        TextMeshProUGUI text = CreateText("Label", image.transform, label, 52f, TextColor, FontStyles.Bold);
        Stretch(text.rectTransform);
        return button;
    }

    static GameObject CreateEmptyChild(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    static TextMeshProUGUI CreateText(string name, Transform parent, string text,
                                      float size, Color color, FontStyles style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void SetPreferredHeight(GameObject go, float height)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        le.preferredHeight = height;
    }

    static void SetPreferredSize(GameObject go, float width, float height)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        le.preferredWidth = width;
        le.preferredHeight = height;
    }

    // Buttons need an EventSystem that uses the Input System module.
    static void EnsureEventSystem()
    {
        EventSystem system = FindFirstObjectByType<EventSystem>();
        if (system == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            return;
        }

        var standalone = system.GetComponent<StandaloneInputModule>();
        if (standalone != null) Destroy(standalone);

        if (system.GetComponent<InputSystemUIInputModule>() == null)
            system.gameObject.AddComponent<InputSystemUIInputModule>();
    }
}
