
using UnityEngine;

public class RoomIntroManager : MonoBehaviour
{
    [Header("Intro UI")]
    public GameObject introPanel;

    private bool gameStarted = false;

    void Start()
    {
        Time.timeScale = 0f;

        if (introPanel != null)
        {
            introPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Intro Panel is not assigned!");
        }

        gameStarted = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        Time.timeScale = 1f;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        Debug.Log("GAME STARTED!");
    }
}
