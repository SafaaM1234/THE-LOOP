
using UnityEngine;
using System.Collections;

public class EarthquakeManager : MonoBehaviour
{
    public Transform playerCamera;
    public Transform room;
    
    public float duration = 999f;
    public float intensity = 0.08f;
    public float speed = 15f;

    private Vector3 cameraOriginalPosition;
    private Vector3 roomOriginalPosition;

    private bool isShaking = false;

    void Start()
    {
        if (playerCamera != null)
            cameraOriginalPosition = playerCamera.localPosition;

        if (room != null)
            roomOriginalPosition = room.position;
    }

    public void StartEarthquake()
    {
        if (isShaking) return;

        isShaking = true;
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (playerCamera != null)
            {
                Vector3 offset = Random.insideUnitSphere * intensity;
                playerCamera.localPosition =
                    cameraOriginalPosition + offset;
            }

            if (room != null)
            {
                Vector3 offset = Random.insideUnitSphere * intensity;
                room.position = roomOriginalPosition + offset;
            }

            yield return null;
        }
    }
}
