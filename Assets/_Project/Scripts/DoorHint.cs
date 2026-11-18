
using UnityEngine;

public class DoorHint : MonoBehaviour
{
    public Transform player;
    public GameObject interactionText;

    public float detectionDistance = 3f;

    void Update()
    {
        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= detectionDistance)
        {
            interactionText.SetActive(true);
        }
        else
        {
            interactionText.SetActive(false);
        }
    }
}
