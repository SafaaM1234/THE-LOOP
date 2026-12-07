
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransition1 : MonoBehaviour
{
    public string nextRoomName = "Forest";

    private bool hasTransitioned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTransitioned)
        {
            hasTransitioned = true;

            Time.timeScale = 1f;

            SceneManager.LoadScene(nextRoomName);
        }
    }
}
