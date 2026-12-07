using UnityEngine;

public class RotateClock : MonoBehaviour
{
    public float rotationSpeed = 30f;

    void Update()
    {
        if (FreezeManager.IsFrozen)
            return;

        transform.Rotate(
            Vector3.up * rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}