
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransition : MonoBehaviour
{
    public string nextRoomName = "Shadow";
    [SerializeField] ExitDoor requiredExitDoor;

    private bool hasTransitioned = false;

    private void Awake()
    {
        if (nextRoomName == "Watcher" && !requiredExitDoor)
        {
            Debug.LogError("A transition to Watcher must reference the ExitDoor that gates it.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "WhiteRoom")
            GameSessionTimer.BeginIfNeeded();
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Player") || other.GetComponentInParent<Interactor>()) && !hasTransitioned)
        {
            if (requiredExitDoor && !requiredExitDoor.IsOpen) return;
            LoadNextRoom();
        }
    }

    public void TransitionAfterDoorOpened(ExitDoor openedDoor)
    {
        if (!requiredExitDoor || openedDoor != requiredExitDoor || !openedDoor.IsOpen)
        {
            Debug.LogError("RoomTransition requires its configured ExitDoor to be open before transitioning.", this);
            return;
        }

        LoadNextRoom();
    }

    void LoadNextRoom()
    {
        if (hasTransitioned) return;
        hasTransitioned = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextRoomName);
    }
}
