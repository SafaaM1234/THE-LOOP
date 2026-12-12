using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CodeRevealPanel : MonoBehaviour
{
    const float DisplayDuration = 2f;
    const float FadeDuration = 0.2f;
    const int CanvasOrder = 450;

    static CodeRevealPanel instance;

    CanvasGroup canvasGroup;
    TextMeshProUGUI codeLabel;
    Coroutine displayRoutine;

    public static void Show(string code)
    {
        if (!instance)
        {
            GameObject panelObject = new GameObject("CodeRevealPanel");
            instance = panelObject.AddComponent<CodeRevealPanel>();
        }

        if (instance.displayRoutine != null)
            instance.StopCoroutine(instance.displayRoutine);
        instance.displayRoutine = instance.StartCoroutine(instance.DisplayCode(code));
    }

    void Awake()
    {
        instance = this;
        BuildPanel();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void BuildPanel()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = CanvasOrder;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        Image shadow = CreateImage("Shadow", transform, new Color(0f, 0f, 0f, 0.52f));
        Stretch(shadow.rectTransform);

        Image border = CreateImage("Gold Border", transform, new Color(0.62f, 0.43f, 0.19f, 0.96f));
        SetCenteredRect(border.rectTransform, new Vector2(540f, 350f));

        Image panel = CreateImage("Panel", border.transform, new Color(0.035f, 0.028f, 0.025f, 0.96f));
        StretchWithInset(panel.rectTransform, 4f);

        VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(28, 28, 34, 34);
        layout.spacing = 14f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        AddText("Title", panel.transform, "SECRET CODE", 34f,
            new Color(0.84f, 0.68f, 0.42f, 1f), FontStyles.Bold, 54f);
        codeLabel = AddText("Code", panel.transform, "4271", 104f,
            new Color(0.96f, 0.91f, 0.78f, 1f), FontStyles.Bold, 142f);
        AddText("Subtitle", panel.transform, "MEMORIZE IT", 25f,
            new Color(0.76f, 0.65f, 0.47f, 1f), FontStyles.Normal, 48f);
    }

    IEnumerator DisplayCode(string code)
    {
        codeLabel.text = code;
        // Keep the total on-screen time at two seconds, including the fades.
        yield return Fade(0f, 1f, FadeDuration);
        yield return new WaitForSecondsRealtime(DisplayDuration - FadeDuration * 2f);
        yield return Fade(1f, 0f, FadeDuration);
        canvasGroup.alpha = 0f;
        displayRoutine = null;
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }
        canvasGroup.alpha = to;
    }

    static Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static TextMeshProUGUI AddText(string objectName, Transform parent, string text, float fontSize,
        Color color, FontStyles fontStyle, float preferredHeight)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        textObject.GetComponent<LayoutElement>().preferredHeight = preferredHeight;
        return label;
    }

    static void SetCenteredRect(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void StretchWithInset(RectTransform rect, float inset)
    {
        Stretch(rect);
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }
}
