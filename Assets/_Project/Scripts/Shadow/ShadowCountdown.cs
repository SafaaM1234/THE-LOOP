using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Compte à rebours de la salle Shadow : le joueur doit sortir avant la fin.
/// Pendant les dernières secondes, seuls les BORDS de l'écran rougissent, avec une lumière qui pulse
/// (de plus en plus vite). À 0 : défaite, R relance la partie.
/// Compatible avec le projet existant (Input Manager classique, ExitDoor, PlayerInteraction, GameSessionTimer).
/// Le contour rouge est dessiné par le script lui-même : aucune image à importer.
/// </summary>
public sealed class ShadowCountdown : MonoBehaviour
{
    [SerializeField] float timeLimit = 60f;
    [SerializeField] float warningTime = 15f;
    [SerializeField] TMP_Text timerText;
    [SerializeField] Image redOverlay;          // Image plein écran : le script y dessine le contour rouge
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] PlayerInteraction player;  // verrouille E pendant la défaite
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] PlayerLook playerLook;
    [SerializeField] ExitDoor exitDoor;
    [SerializeField] Sprite gameOverBackground;
    [SerializeField] Rect restartButtonArea = new Rect(0.35f, 0.06f, 0.3f, 0.18f);
    [SerializeField] string restartSceneName = "Shadow";

    [Header("Contour rouge pulsant")]
    [SerializeField, Range(0.1f, 1f)] float maxIntensity = 0.9f;
    [SerializeField, Range(0.1f, 0.8f)] float clearCenter = 0.35f;   // plus grand = centre plus dégagé
    [SerializeField] float slowPulseSpeed = 2.5f;                    // au début de l'alerte
    [SerializeField] float fastPulseSpeed = 8f;                      // juste avant 0

    float remaining;
    bool lost;
    bool referencesValid = true;
    CanvasGroup gameOverCanvasGroup;
    TMP_FontAsset gameOverFont;
    Texture2D vignetteTexture;
    Sprite vignetteSprite;

    void Awake()
    {
        if (player)
        {
            if (!playerMovement) playerMovement = player.GetComponent<PlayerMovement>();
            if (!playerLook) playerLook = player.GetComponentInChildren<PlayerLook>();
        }
        if (!exitDoor) exitDoor = FindFirstObjectByType<ExitDoor>();

        if (!timerText) { Debug.LogError("ShadowCountdown : champ 'timerText' vide", this); referencesValid = false; }
        if (!redOverlay) { Debug.LogError("ShadowCountdown : champ 'redOverlay' vide", this); referencesValid = false; }
        if (!gameOverPanel) { Debug.LogError("ShadowCountdown : champ 'gameOverPanel' vide", this); referencesValid = false; }
        if (!player) { Debug.LogError("ShadowCountdown : champ 'player' vide", this); referencesValid = false; }
        if (!playerMovement) { Debug.LogError("ShadowCountdown : champ 'playerMovement' vide", this); referencesValid = false; }
        if (!playerLook) { Debug.LogError("ShadowCountdown : champ 'playerLook' vide", this); referencesValid = false; }
        if (!exitDoor) { Debug.LogError("ShadowCountdown : champ 'exitDoor' vide", this); referencesValid = false; }
        if (timeLimit <= 0f) { Debug.LogError("ShadowCountdown : 'timeLimit' doit être > 0", this); referencesValid = false; }
        if (!referencesValid) { enabled = false; return; }

        BuildVignette();
        BuildGameOverUI();
        remaining = timeLimit;
        gameOverPanel.SetActive(false);
        SetOverlayAlpha(0f);
    }

    void OnDestroy()
    {
        if (vignetteSprite) Destroy(vignetteSprite);
        if (vignetteTexture) Destroy(vignetteTexture);
    }

    void Update()
    {
        if (lost)
        {
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            timerText.text = "0";
            Lose();
            return;
        }

        timerText.text = Mathf.CeilToInt(remaining).ToString();

        // A completed escape stops the countdown while time remains.
        if (exitDoor.IsOpen)
        {
            SetOverlayAlpha(0f);
            enabled = false;
            return;
        }

        float danger = remaining < warningTime ? 1f - remaining / warningTime : 0f;
        PulseOverlay(danger);
    }

    void Lose()
    {
        if (lost) return;
        lost = true;

        SetOverlayAlpha(0f);
        gameOverPanel.SetActive(true);

        if (playerMovement) playerMovement.enabled = false;
        if (playerLook) playerLook.enabled = false;

        // The Shadow scene has more than one Interactor on the player; lock all of them.
        Interactor[] interactionSystems = player.GetComponents<Interactor>();
        foreach (Interactor interactionSystem in interactionSystems)
        {
            interactionSystem.SetControls(false);
            if (interactionSystem is PlayerInteraction playerInteraction)
                playerInteraction.Lock();
            else
                interactionSystem.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
        StartCoroutine(FadeInGameOverUI());
    }

    void BuildGameOverUI()
    {
        TMP_Text[] existingText = gameOverPanel.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in existingText)
        {
            if (!gameOverFont) gameOverFont = text.font;
            text.gameObject.SetActive(false);
        }

        Image background = gameOverPanel.GetComponent<Image>();
        if (!background) background = gameOverPanel.AddComponent<Image>();
        background.color = new Color(0.015f, 0.012f, 0.02f, 0.94f);
        background.raycastTarget = true;

        gameOverCanvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
        if (!gameOverCanvasGroup) gameOverCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();
        gameOverCanvasGroup.alpha = 0f;
        gameOverCanvasGroup.interactable = true;
        gameOverCanvasGroup.blocksRaycasts = true;

        gameOverPanel.transform.SetAsLastSibling();

        Image backgroundImage = CreatePanelImage("TimeoutBackground", gameOverPanel.transform,
            Color.white, Vector2.zero, Vector2.zero);
        RectTransform backgroundRect = backgroundImage.rectTransform;
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        backgroundImage.sprite = gameOverBackground;
        backgroundImage.preserveAspect = true;
        backgroundImage.raycastTarget = false;

        if (!gameOverBackground)
            BuildFallbackGameOverCard();

        BuildRestartButton();
    }

    void BuildFallbackGameOverCard()
    {
        Image goldFrame = CreatePanelImage("TimeoutGoldFrame", gameOverPanel.transform,
            new Color(0.60f, 0.43f, 0.20f, 0.96f), new Vector2(1120f, 500f), Vector2.zero);
        CreatePanelImage("TimeoutCard", goldFrame.transform,
            new Color(0.035f, 0.025f, 0.03f, 0.98f), new Vector2(1110f, 490f), Vector2.zero);

        CreatePanelText("TimeoutTitle", goldFrame.transform, "TIME'S UP!", 84f,
            new Color(0.62f, 0.12f, 0.12f, 1f), new Vector2(0f, 112f), new Vector2(1020f, 120f), FontStyles.Bold);
        CreatePanelImage("TimeoutDivider", goldFrame.transform,
            new Color(0.70f, 0.53f, 0.29f, 0.9f), new Vector2(430f, 3f), new Vector2(0f, 38f));
        CreatePanelText("TimeoutSubtitle", goldFrame.transform, "YOU RAN OUT OF TIME", 48f,
            new Color(0.84f, 0.70f, 0.46f, 1f), new Vector2(0f, -28f), new Vector2(1020f, 90f), FontStyles.Bold);
        CreatePanelText("RestartHint", goldFrame.transform, "PRESS R TO REPLAY", 24f,
            new Color(0.70f, 0.62f, 0.49f, 1f), new Vector2(0f, -154f), new Vector2(1020f, 48f), FontStyles.Normal);
    }

    void BuildRestartButton()
    {
        GameObject buttonObject = new GameObject("RestartButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(gameOverPanel.transform, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(restartButtonArea.x, restartButtonArea.y);
        rect.anchorMax = new Vector2(restartButtonArea.x + restartButtonArea.width,
            restartButtonArea.y + restartButtonArea.height);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = buttonObject.GetComponent<Image>();
        image.color = gameOverBackground ? new Color(1f, 1f, 1f, 0f) : new Color(0.15f, 0.07f, 0.05f, 0.92f);
        image.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(Restart);

        if (!gameOverBackground)
        {
            TextMeshProUGUI label = CreateButtonLabel(buttonObject.transform, "RESTART", 26f,
                new Color(0.84f, 0.70f, 0.46f, 1f));
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
        }
    }

    IEnumerator FadeInGameOverUI()
    {
        const float fadeDuration = 0.8f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeDuration);
            gameOverCanvasGroup.alpha = Mathf.SmoothStep(0f, 1f, progress);
            yield return null;
        }

        gameOverCanvasGroup.alpha = 1f;
    }

    Image CreatePanelImage(string objectName, Transform parent, Color color, Vector2 size, Vector2 position)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    void CreatePanelText(string objectName, Transform parent, string value, float fontSize,
        Color color, Vector2 position, Vector2 size, FontStyles style)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.font = gameOverFont;
        label.text = value;
        label.fontSize = fontSize;
        label.fontStyle = style;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
    }

    TextMeshProUGUI CreateButtonLabel(Transform parent, string value, float fontSize, Color color)
    {
        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = gameOverFont;
        label.text = value;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        GameSessionTimer.Reset();
        SceneManager.LoadScene(restartSceneName);
    }

    // danger : 0 = rien, 1 = alerte maximale. La pulsation accélère avec le danger.
    void PulseOverlay(float danger)
    {
        if (danger <= 0f) { SetOverlayAlpha(0f); return; }
        float speed = Mathf.Lerp(slowPulseSpeed, fastPulseSpeed, danger);
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * speed);
        SetOverlayAlpha(maxIntensity * danger * Mathf.Lerp(0.35f, 1f, pulse));
    }

    void SetOverlayAlpha(float a)
    {
        redOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01(a));
    }

    // Texture rouge : transparente au centre, de plus en plus opaque vers les bords.
    void BuildVignette()
    {
        const int size = 128;
        vignetteTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.4142f;     // 0 au centre, 1 dans les coins
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(clearCenter, 1f, d));
                pixels[y * size + x] = new Color32(255, 0, 0, (byte)Mathf.RoundToInt(a * 255f));
            }
        }
        vignetteTexture.SetPixels32(pixels);
        vignetteTexture.Apply();

        vignetteSprite = Sprite.Create(vignetteTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        redOverlay.sprite = vignetteSprite;
        redOverlay.type = Image.Type.Simple;
        redOverlay.preserveAspect = false;
        redOverlay.raycastTarget = false;
    }
}
