
using UnityEngine;

public class PlayerFallDetector : MonoBehaviour
{
    public float fallLimit = -3f;

    public GameOverManager gameOverManager;

    private bool hasFallen = false;

    void Update()
    {
        if (!hasFallen && transform.position.y < fallLimit)
        {
            hasFallen = true;

            gameOverManager.ShowGameOver();
        }
    }
}
