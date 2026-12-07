using UnityEngine;

public class PlayerClockInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 5f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = playerCamera.ScreenPointToRay(
                Input.mousePosition
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactionDistance))
            {
                ClockCollectible clock =
                    hit.collider.GetComponentInParent<ClockCollectible>();

                if (clock != null)
                {
                    clock.Collect();
                }
            }
        }
    }
}