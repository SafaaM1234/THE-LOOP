using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                interactionDistance))
            {
                LeftDoorController door =
                    hit.collider.GetComponentInParent<LeftDoorController>();

                if (door != null)
                {
                    door.Interact();
                }
            }
        }
    }
}