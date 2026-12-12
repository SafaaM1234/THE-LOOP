using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// HUD d'inventaire de la salle Shadow : panneau élégant en haut à droite qui affiche
/// les objets obtenus. Entièrement créé par code, aucune configuration dans la scène.
/// Utilise Inventory.ItemAdded / ItemRemoved et les IDs Inventory.SmallKeyId, ExitKeyId.
/// </summary>
public sealed class ShadowInventoryUI : MonoBehaviour
{
    // Palette : charbon, or antique, beige
    static readonly Color PanelColor = new Color(0.035f, 0.032f, 0.034f, 0.9f);
    static readonly Color SlotColor  = new Color(0.085f, 0.075f, 0.07f, 0.95f);
    static readonly Color GoldColor  = new Color(0.80f, 0.66f, 0.42f, 1f);
    static readonly Color BrightGold = new Color(0.96f, 0.78f, 0.45f, 1f);
    static readonly Color BeigeColor = new Color(0.93f, 0.88f, 0.78f, 1f);
    static readonly Color MutedColor = new Color(0.56f, 0.51f, 0.45f, 1f);
    static readonly Color BloodRed   = new Color(0.62f, 0.10f, 0.09f, 1f);
    static readonly Color PaperColor = new Color(0.86f, 0.80f, 0.67f, 1f);
    static readonly Color InkColor   = new Color(0.14f, 0.09f, 0.06f, 1f);

    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    const float PanelWidth = 264f;
    const float SlotHeight = 64f;
    const float IconSize = 46f;
    const float FadeDuration = 0.3f;
    const float PopDuration = 0.25f;

    // Derrière le HUD principal (sortingOrder 0) pour que l'écran de défaite reste au-dessus,
    // mais sous les notifications (400) et le clavier (500).
    const int SortingOrder = -5;

    enum SlotIcon { Key, Note }

    sealed class Slot
    {
        public GameObject root;
        public RectTransform rect;
        public CanvasGroup group;
        public bool visible;
    }

    static ShadowInventoryUI instance;
    static Sprite ringSprite;

    readonly Dictionary<string, Slot> slots = new Dictionary<string, Slot>();
    Inventory inventory;
    RectTransform panelRect;
    CanvasGroup panelGroup;
    bool panelShown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void InstallForShadowScene()
    {
        if (SceneManager.GetActiveScene().name != "Shadow") return;
        if (FindFirstObjectByType<ShadowInventoryUI>()) return;

        new GameObject("ShadowInventoryUI").AddComponent<ShadowInventoryUI>();
    }

    void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        inventory = FindFirstObjectByType<Inventory>();
        if (!inventory)
        {
            Debug.LogWarning("ShadowInventoryUI : aucun Inventory dans la scène.", this);
            enabled = false;
            return;
        }

        BuildUI();

        inventory.ItemAdded += OnInventoryChanged;
        inventory.ItemRemoved += OnInventoryChanged;

        foreach (KeyValuePair<string, Slot> pair in slots)
            SetSlotVisible(pair.Key, inventory.Has(pair.Key), false);

        UpdatePanel(false);
    }

    void OnDestroy()
    {
        if (inventory)
        {
            inventory.ItemAdded -= OnInventoryChanged;
            inventory.ItemRemoved -= OnInventoryChanged;
        }

        if (instance == this)
        {
            instance = null;

            if (ringSprite)
            {
                Destroy(ringSprite.texture);
                Destroy(ringSprite);
                ringSprite = null;
            }
        }
    }

    void OnInventoryChanged(string itemId, int amount)
    {
        if (!slots.ContainsKey(itemId)) return;

        SetSlotVisible(itemId, inventory.Has(itemId), true);
        UpdatePanel(true);
    }

    // ---------- Logique d'affichage ----------

    void SetSlotVisible(string itemId, bool visible, bool animate)
    {
        if (!slots.TryGetValue(itemId, out Slot slot)) return;
        if (slot.visible == visible) return;

        slot.visible = visible;
        slot.root.SetActive(visible);

        if (!visible) return;

        if (animate)
        {
            StartCoroutine(PopIn(slot));
        }
        else
        {
            slot.rect.localScale = Vector3.one;
            slot.group.alpha = 1f;
        }
    }

    void UpdatePanel(bool animate)
    {
        bool anyVisible = false;
        foreach (Slot slot in slots.Values)
            anyVisible |= slot.visible;

        if (anyVisible == panelShown) return;
        panelShown = anyVisible;

        panelRect.gameObject.SetActive(anyVisible);
        if (!anyVisible) return;

        if (animate)
        {
            panelGroup.alpha = 0f;
            StartCoroutine(FadeTo(panelGroup, 1f, FadeDuration));
        }
        else
        {
            panelGroup.alpha = 1f;
        }
    }

    // Petit effet d'apparition quand un objet est obtenu.
    IEnumerator PopIn(Slot slot)
    {
        slot.group.alpha = 0f;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / PopDuration)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            slot.group.alpha = e;
            slot.rect.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, e);
            yield return null;
        }
        slot.group.alpha = 1f;
        slot.rect.localScale = Vector3.one;
    }

    IEnumerator FadeTo(CanvasGroup group, float target, float duration)
    {
        float start = group.alpha;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            group.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        group.alpha = target;
    }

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

        // Panneau : haut à droite, sous le chrono
        GameObject panel = new GameObject("InventoryPanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        panel.transform.SetParent(transform, false);
        panelRect = panel.GetComponent<RectTransform>();
        Place(panelRect, new Vector2(1f, 1f), new Vector2(1f, 1f),
              new Vector2(-24f, -128f), new Vector2(PanelWidth, 0f));

        panelGroup = panel.GetComponent<CanvasGroup>();
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = false;

        Image background = panel.GetComponent<Image>();
        background.color = PanelColor;
        background.raycastTarget = false;

        Shadow shadow = panel.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        shadow.effectDistance = new Vector2(0f, -4f);

        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(GoldColor.r, GoldColor.g, GoldColor.b, 0.5f);
        outline.effectDistance = new Vector2(1f, -1f);

        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(14, 14, 14, 14);
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = panel.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // En-tête et filet doré
        TextMeshProUGUI header = CreateText("Header", panelRect, "INVENTORY", 17f, GoldColor,
            FontStyles.Bold, TextAlignmentOptions.Center);
        header.characterSpacing = 8f;
        SetLayoutHeight(header.gameObject, 26f);

        Image divider = CreateImage("Divider", panelRect,
            new Color(GoldColor.r, GoldColor.g, GoldColor.b, 0.45f));
        SetLayoutHeight(divider.gameObject, 1f);

        // Objets
        CreateSlot(Inventory.SmallKeyId, "SMALL KEY", "A rusted key, heavy and cold.",
                   GoldColor, SlotIcon.Key, BeigeColor);
        CreateSlot(Inventory.ExitKeyId, "EXIT KEY", "It unlocks the way out.",
                   BrightGold, SlotIcon.Key, BrightGold);

        panelRect.gameObject.SetActive(false);
    }

    void CreateSlot(string itemId, string title, string subtitle, Color accent, SlotIcon icon, Color iconColor)
    {
        GameObject root = new GameObject(itemId + "Slot",
            typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(LayoutElement));
        root.transform.SetParent(panelRect, false);

        Image background = root.GetComponent<Image>();
        background.color = SlotColor;
        background.raycastTarget = false;
        root.GetComponent<LayoutElement>().preferredHeight = SlotHeight;

        // Barre d'accent à gauche
        Image bar = CreateImage("Accent", root.transform, accent);
        StretchTo(bar.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f),
                  Vector2.zero, new Vector2(3f, 0f));

        // Icône
        RectTransform iconRect = CreateEmpty("Icon", root.transform);
        Place(iconRect, new Vector2(0f, 0.5f), Center, new Vector2(38f, 0f), new Vector2(IconSize, IconSize));

        if (icon == SlotIcon.Key) BuildKeyIcon(iconRect, iconColor);
        else BuildNoteIcon(iconRect);

        // Titre et sous-titre
        TextMeshProUGUI titleText = CreateText("Title", root.transform, title, 19f, BeigeColor,
            FontStyles.Bold, TextAlignmentOptions.BottomLeft);
        titleText.characterSpacing = 2f;
        StretchTo(titleText.rectTransform, new Vector2(0f, 0.5f), Vector2.one,
                  new Vector2(68f, 0f), new Vector2(-12f, -8f));

        TextMeshProUGUI subtitleText = CreateText("Subtitle", root.transform, subtitle, 13f, MutedColor,
            FontStyles.Italic, TextAlignmentOptions.TopLeft);
        StretchTo(subtitleText.rectTransform, Vector2.zero, new Vector2(1f, 0.5f),
                  new Vector2(68f, 8f), new Vector2(-12f, 0f));

        root.SetActive(false);

        slots.Add(itemId, new Slot
        {
            root = root,
            rect = root.GetComponent<RectTransform>(),
            group = root.GetComponent<CanvasGroup>(),
            visible = false
        });
    }

    // Clé : anneau, tige et deux dents, construits avec des formes simples.
    static void BuildKeyIcon(RectTransform parent, Color color)
    {
        Image ring = CreateImage("Ring", parent, color);
        ring.sprite = GetRingSprite();
        ring.preserveAspect = true;
        Place(ring.rectTransform, Center, Center, new Vector2(-9f, 0f), new Vector2(22f, 22f));

        CreatePart("Shaft", parent, color, new Vector2(11f, 0f), new Vector2(20f, 4f));
        CreatePart("ToothA", parent, color, new Vector2(14f, -6f), new Vector2(3f, 8f));
        CreatePart("ToothB", parent, color, new Vector2(19f, -5f), new Vector2(3f, 6f));
    }

    // Note : papier jauni avec le code écrit à l'encre, légèrement incliné.
    static void BuildNoteIcon(RectTransform parent)
    {
        Image paper = CreateImage("Paper", parent, PaperColor);
        Place(paper.rectTransform, Center, Center, Vector2.zero, new Vector2(40f, 32f));
        paper.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -4f);

        TextMeshProUGUI digits = CreateText("Digits", paper.rectTransform, "4271", 15f, InkColor,
            FontStyles.Bold, TextAlignmentOptions.Center);
        digits.characterSpacing = 2f;
        StretchTo(digits.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    static void CreatePart(string name, Transform parent, Color color, Vector2 position, Vector2 size)
    {
        Image part = CreateImage(name, parent, color);
        Place(part.rectTransform, Center, Center, position, size);
    }

    // Anneau doux généré une seule fois : plein, creux au centre.
    static Sprite GetRingSprite()
    {
        if (ringSprite) return ringSprite;

        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                float outer = Mathf.Clamp01((1f - d) / 0.04f);
                float inner = Mathf.Clamp01((d - 0.62f) / 0.04f);
                byte alpha = (byte)(Mathf.Min(outer, inner) * 255f);

                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        ringSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        return ringSprite;
    }

    // ---------- Helpers UI ----------

    static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static RectTransform CreateEmpty(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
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
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        return tmp;
    }

    static void SetLayoutHeight(GameObject go, float height)
    {
        var element = go.AddComponent<LayoutElement>();
        element.preferredHeight = height;
    }

    static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static void StretchTo(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax,
                          Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}
