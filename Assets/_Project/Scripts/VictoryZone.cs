using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Attach only to the actual final scene and set Final Scene Name to that scene's exact name.</summary>
public sealed class VictoryZone : MonoBehaviour
{
    [SerializeField] string finalSceneName = "";
    bool won;

    void Awake()
    {
        string activeSceneName = SceneManager.GetActiveScene().name;
        if (string.IsNullOrWhiteSpace(finalSceneName))
            Debug.LogError("VictoryZone requires the exact final scene name in Final Scene Name.", this);
        else if (IsForbiddenGameplayScene(activeSceneName) || activeSceneName != finalSceneName)
            Debug.LogError($"VictoryZone is only valid in the configured final scene '{finalSceneName}', not '{activeSceneName}'.", this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (won || !other.CompareTag("Player")) return;
        string activeSceneName = SceneManager.GetActiveScene().name;
        if (string.IsNullOrWhiteSpace(finalSceneName) || IsForbiddenGameplayScene(activeSceneName) || activeSceneName != finalSceneName)
            return;

        won = true;
        ShowVictory(GameSessionTimer.ElapsedSeconds);
    }

    static bool IsForbiddenGameplayScene(string sceneName)
    {
        return sceneName == "Shadow" || sceneName == "Watcher";
    }

    void ShowVictory(float elapsed)
    {
        GameObject canvasObject = new GameObject("VictoryCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        GameObject panel = new GameObject("VictoryPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.9f);

        GameObject label = new GameObject("VictoryText", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(panel.transform, false);
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.1f, 0.4f);
        labelRect.anchorMax = new Vector2(0.9f, 0.7f);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.text = $"VICTOIRE !\nTemps total : {elapsed:0.0} s\nAppuyez sur R pour recommencer depuis WhiteRoom";
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 34f;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!won || !Input.GetKeyDown(KeyCode.R)) return;
        Time.timeScale = 1f;
        GameSessionTimer.Reset();
        SceneManager.LoadScene("WhiteRoom");
    }
}
