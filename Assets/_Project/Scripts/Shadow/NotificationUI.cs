using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Notification centrale réutilisable, créée par code (aucune configuration dans la scène).
/// Exemple : NotificationUI.Show("KEY FOUND!", "You found a mysterious key.", keyIcon, sound, 3f, "ITEM ACQUIRED");
/// </summary>
public sealed class NotificationUI : MonoBehaviour
{
    static NotificationUI instance;

    static readonly Color Charcoal  = new Color(0.04f, 0.04f, 0.05f, 0.92f);
    static readonly Color Gold      = new Color(0.80f, 0.68f, 0.45f, 1f);
    static readonly Color Beige     = new Color(0.95f, 0.91f, 0.82f, 1f);
    static readonly Color SoftBeige = new Color(0.76f, 0.73f, 0.67f, 1f);

    const float FadeInTime  = 0.35f;
    const float FadeOutTime = 0.6f;
    const float BorderWidth = 2f;

    struct Request
    {
        public string label;
        public string title;
        public string body;
        public Sprite icon;
        public AudioClip sound;
        public float duration;
    }

    readonly Queue<Request> queue = new Queue<Request>();
    Coroutine runner;

    RectTransform panel;
    CanvasGroup group;
    Image icon;
    TextMeshProUGUI labelText;
    TextMeshProUGUI titleText;
    TextMeshProUGUI bodyText;
    RectTransform fallbackKeyIcon;
    AudioSource audioSource;

    public static void Show(string title, string body, Sprite icon = null, AudioClip sound = null,
                            float duration = 3f, string label = "ITEM ACQUIRED")
    {
        if (instance == null)
            new GameObject("NotificationUI").AddComponent<NotificationUI>();

        instance.queue.Enqueue(new Request
        {
            label = label,
            title = title,
            body = body,
            icon = icon,
            sound = sound,
            duration = Mathf.Max(0.5f, duration)
        });

        if (instance.runner == null)
            instance.runner = instance.StartCoroutine(instance.Run());
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        BuildUI();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Update()
    {
        Transform pulsingIcon = icon.enabled ? icon.rectTransform : fallbackKeyIcon;
        if (!pulsingIcon || !pulsingIcon.gameObject.activeSelf) return;

        // Légère pulsation de l'icône
        pulsingIcon.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 2.2f) * 0.03f);
    }

    IEnumerator Run()
    {
        while (queue.Count > 0)
        {
            Request r = queue.Dequeue();

            labelText.text = r.label;
            titleText.text = r.title;
            bodyText.text = r.body;
            icon.sprite = r.icon;
            icon.enabled = r.icon != null;
            fallbackKeyIcon.gameObject.SetActive(r.icon == null);

            if (r.sound) audioSource.PlayOneShot(r.sound);

            yield return Animate(0f, 1f, FadeInTime);
            yield return new WaitForSecondsRealtime(r.duration);
            yield return Animate(1f, 0f, FadeOutTime);
        }

        runner = null;
    }

    IEnumerator Animate(float from, float to, float duration)
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            group.alpha = Mathf.Lerp(from, to, e);
            // Apparition : légère montée d'échelle. Disparition : léger rétrécissement.
            panel.localScale = Vector3.one * (to > from ? Mathf.Lerp(0.85f, 1f, e) : Mathf.Lerp(1f, 0.97f, e));
            yield return null;
        }

        group.alpha = to;
        panel.localScale = Vector3.one * (to > from ? 1f : 0.97f);
    }

    void BuildUI()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Pas de GraphicRaycaster : la notification ne bloque aucun clic.

        var panelObject = new GameObject("Panel", typeof(RectTransform), typeof(CanvasGroup));
        panelObject.transform.SetParent(transform, false);
        panel = panelObject.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(640f, 220f);

        group = panelObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        // Bordure dorée fine et fond charbon
        Image border = CreateImage("Border", panel, Gold);
        Stretch(border.rectTransform, 0f);

        Image background = CreateImage("Background", panel, Charcoal);
        Stretch(background.rectTransform, BorderWidth);

        // Key icon on the left. A supplied sprite replaces the simple code-drawn key.
        icon = CreateImage("Icon", panel, Color.white);
        icon.preserveAspect = true;
        PlaceTopCenter(icon.rectTransform, new Vector2(-250f, -62f), new Vector2(72f, 72f));
        icon.enabled = false;

        fallbackKeyIcon = CreateFallbackKeyIcon(panel);

        // Text sits to the right of the icon.
        labelText = CreateText("Label", panel, 22f, Gold, FontStyles.Normal);
        PlaceTopCenter(labelText.rectTransform, new Vector2(55f, -25f), new Vector2(470f, 30f));

        // Titre avec une ombre douce
        titleText = CreateText("Title", panel, 48f, Beige, FontStyles.Bold);
        PlaceTopCenter(titleText.rectTransform, new Vector2(55f, -58f), new Vector2(470f, 60f));
        Shadow shadow = titleText.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(2f, -2f);

        // Message
        bodyText = CreateText("Body", panel, 24f, SoftBeige, FontStyles.Normal);
        PlaceTopCenter(bodyText.rectTransform, new Vector2(55f, -125f), new Vector2(470f, 40f));
    }

    static RectTransform CreateFallbackKeyIcon(Transform parent)
    {
        Color gold = Gold;
        var root = new GameObject("KeyIcon", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(-250f, -50f);
        rect.sizeDelta = new Vector2(72f, 72f);

        AddKeyPart("RingTop", root.transform, gold, new Vector2(0f, -2f), new Vector2(34f, 8f));
        AddKeyPart("RingBottom", root.transform, gold, new Vector2(0f, -26f), new Vector2(34f, 8f));
        AddKeyPart("RingLeft", root.transform, gold, new Vector2(-13f, -10f), new Vector2(8f, 16f));
        AddKeyPart("RingRight", root.transform, gold, new Vector2(13f, -10f), new Vector2(8f, 16f));
        AddKeyPart("Shaft", root.transform, gold, new Vector2(37f, -14f), new Vector2(34f, 8f));
        AddKeyPart("Tooth", root.transform, gold, new Vector2(45f, -21f), new Vector2(8f, 14f));
        root.SetActive(false);
        return rect;
    }

    static void AddKeyPart(string name, Transform parent, Color color, Vector2 position, Vector2 size)
    {
        Image part = CreateImage(name, parent, color);
        RectTransform rect = part.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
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

    static TextMeshProUGUI CreateText(string name, Transform parent, float size, Color color, FontStyles style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = size;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }

    static void PlaceTopCenter(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
