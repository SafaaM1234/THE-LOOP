using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Écran de fin style fenêtre "System" (Solo Leveling) : panneau sombre translucide,
/// bordures bleues, coins en crochets et halo qui pulse. Entièrement créé par code.
/// </summary>
public sealed class EndingScreenUI : MonoBehaviour
{
    public event Action RestartClicked;

    static readonly Color PanelColor   = new Color(0.012f, 0.025f, 0.05f, 0.92f);
    static readonly Color BlueBright   = new Color(0.30f, 0.72f, 1f, 1f);
    static readonly Color BlueGlow     = new Color(0.18f, 0.50f, 1f, 1f);
    static readonly Color BlueSoft     = new Color(0.62f, 0.86f, 1f, 1f);
    static readonly Color TextWhite    = new Color(0.94f, 0.97f, 1f, 1f);
    static readonly Color ButtonNormal = new Color(0.03f, 0.07f, 0.13f, 0.95f);
    static readonly Color ButtonHover  = new Color(0.10f, 0.28f, 0.55f, 1f);
    static readonly Color ButtonPress  = new Color(0.20f, 0.50f, 0.90f, 1f);
    static readonly Vector2 Center     = new Vector2(0.5f, 0.5f);

    const float PanelWidth       = 1000f;
    const float PanelHeight      = 520f;
    const float BracketLength    = 70f;
    const float BracketThickness = 3f;
    const int   SortingOrder     = 900;

    [Header("Test")]
    [Tooltip("Coché = le bouton RESTART est visible dès le lancement (pour tester).")]
    [SerializeField] bool showRestartOnStart = false;

    Image fadeOverlay;
    RectTransform messageRect;
    CanvasGroup messageGroup;
    Image glow;
    TextMeshProUGUI messageText;
    Button restartButton;

    void Awake()
    {
        EnsureEventSystem();
        BuildUI();

        SetOverlayAlpha(0f);
        messageGroup.alpha = showRestartOnStart ? 1f : 0f;
        restartButton.gameObject.SetActive(showRestartOnStart);
    }

    void Update()
    {
        // Halo bleu qui respire doucement
        if (glow)
        {
            float alpha = 0.12f + 0.06f * Mathf.Sin(Time.unscaledTime * 2.5f);
            glow.color = new Color(BlueGlow.r, BlueGlow.g, BlueGlow.b, alpha);
        }

        // Tant que RESTART est affiché, le curseur doit être libre et visible.
        // Sinon un script de joueur (PlayerLook) peut le verrouiller au centre.
        if (restartButton && restartButton.gameObject.activeInHierarchy)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // ---------- API publique ----------

    public void SetOverlayAlpha(float alpha)
    {
        fadeOverlay.color = new Color(0f, 0f, 0f, Mathf.Clamp01(alpha));
    }

    public IEnumerator FadeOverlay(float target, float duration)
    {
        float start = fadeOverlay.color.a;
        float length = Mathf.Max(0.01f, duration);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / length)
        {
            SetOverlayAlpha(Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        SetOverlayAlpha(target);
    }

    public void SetMessage(string text)
    {
        messageText.text = text;
    }

    public IEnumerator FadeMessage(float target, float duration)
    {
        float start = messageGroup.alpha;
        float length = Mathf.Max(0.01f, duration);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / length)
        {
            messageGroup.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            messageRect.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, messageGroup.alpha);
            yield return null;
        }
        messageGroup.alpha = target;
        messageRect.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, target);
    }

    public void ShowRestartButton(bool visible)
    {
        restartButton.gameObject.SetActive(visible);
    }

    [ContextMenu("Show Restart Button")]
    void ShowRestartFromMenu() => ShowRestartButton(true);

    // ---------- Construction de l'interface ----------

    void BuildUI()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Indispensable : sans GraphicRaycaster, aucun bouton du canvas ne reçoit de clic.
        gameObject.AddComponent<GraphicRaycaster>();

        // Fond noir : créé en premier pour rester sous la fenêtre
        fadeOverlay = CreateImage("FadeOverlay", transform, Color.black);
        Stretch(fadeOverlay.rectTransform, Vector2.zero, Vector2.zero);
        fadeOverlay.raycastTarget = false;

        // Fenêtre centrale
        GameObject groupObject = new GameObject("SystemWindow", typeof(RectTransform), typeof(CanvasGroup));
        groupObject.transform.SetParent(transform, false);
        messageRect = groupObject.GetComponent<RectTransform>();
        messageGroup = groupObject.GetComponent<CanvasGroup>();
        PointRect(messageRect, Center, Center, Vector2.zero, new Vector2(PanelWidth, PanelHeight));

        // Halo bleu derrière le panneau
        glow = CreateImage("Glow", messageRect, BlueGlow);
        Stretch(glow.rectTransform, new Vector2(-28f, -28f), new Vector2(28f, 28f));
        glow.raycastTarget = false;

        // Panneau sombre translucide avec contour bleu
        Image panel = CreateImage("Panel", messageRect, PanelColor);
        Stretch(panel.rectTransform, Vector2.zero, Vector2.zero);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(BlueGlow.r, BlueGlow.g, BlueGlow.b, 0.55f);
        outline.effectDistance = new Vector2(2f, -2f);

        // Coins en crochets
        BuildCorner(messageRect, new Vector2(0f, 1f));
        BuildCorner(messageRect, new Vector2(1f, 1f));
        BuildCorner(messageRect, new Vector2(0f, 0f));
        BuildCorner(messageRect, new Vector2(1f, 0f));

        // En-tête
        TextMeshProUGUI header = CreateText("Header", messageRect, "[ SYSTEM ]", 22f, BlueSoft,
                                            FontStyles.Bold, TextAlignmentOptions.Center);
        header.characterSpacing = 10f;
        Anchor(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
               new Vector2(-300f, -62f), new Vector2(300f, -26f));

        // Message principal
        messageText = CreateText("Message", messageRect, "", 40f, TextWhite,
                                 FontStyles.Bold, TextAlignmentOptions.Center);
        messageText.characterSpacing = 1f;
        Stretch(messageText.rectTransform, new Vector2(90f, 160f), new Vector2(-90f, -100f));

        // Bouton de redémarrage (créé en dernier pour être au-dessus du panneau)
        restartButton = CreateButton(messageRect, "RESTART", 30f, () =>
        {
            Debug.Log("RESTART clicked");
            RestartClicked?.Invoke();
        });
        Anchor(restartButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
               new Vector2(0.5f, 0f), new Vector2(-170f, 44f), new Vector2(170f, 112f));
    }

    void BuildCorner(RectTransform parent, Vector2 corner)
    {
        CreateBar("BracketH", parent, corner, new Vector2(BracketLength, BracketThickness));
        CreateBar("BracketV", parent, corner, new Vector2(BracketThickness, BracketLength));
    }

    void CreateBar(string name, RectTransform parent, Vector2 corner, Vector2 size)
    {
        Image bar = CreateImage(name, parent, BlueBright);
        bar.raycastTarget = false;
        PointRect(bar.rectTransform, corner, corner, Vector2.zero, size);
    }

    static Button CreateButton(Transform parent, string label, float fontSize, Action onClick)
    {
        Image image = CreateImage(label + "Button", parent, ButtonNormal);
        image.raycastTarget = true;   // la surface du bouton doit recevoir les clics

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = ButtonNormal;
        colors.highlightedColor = ButtonHover;
        colors.pressedColor = ButtonPress;
        colors.selectedColor = ButtonHover;
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        Outline outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = BlueGlow;
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        TextMeshProUGUI text = CreateText("Label", image.transform, label, fontSize, BlueSoft,
                                          FontStyles.Bold, TextAlignmentOptions.Center);
        text.characterSpacing = 8f;
        text.raycastTarget = false;   // le texte ne doit pas bloquer le clic du bouton
        Stretch(text.rectTransform, new Vector2(16f, 6f), new Vector2(-16f, -6f));

        button.onClick.AddListener(() => onClick());
        return button;
    }

    static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static TextMeshProUGUI CreateText(string name, Transform parent, string value, float size,
                                      Color color, FontStyles style, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = value;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = true;
        tmp.raycastTarget = false;
        return tmp;
    }

    static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
    {
        Anchor(rect, Vector2.zero, Vector2.one, Center, offsetMin, offsetMax);
    }

    static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot,
                       Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = pivot;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    static void PointRect(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    // Les boutons ont besoin d'un EventSystem avec le module Input System.
    static void EnsureEventSystem()
    {
        EventSystem system = FindFirstObjectByType<EventSystem>();
        if (system == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            return;
        }

        StandaloneInputModule standalone = system.GetComponent<StandaloneInputModule>();
        if (standalone != null) Destroy(standalone);

        if (system.GetComponent<InputSystemUIInputModule>() == null)
            system.gameObject.AddComponent<InputSystemUIInputModule>();
    }
}