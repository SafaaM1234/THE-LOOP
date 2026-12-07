using UnityEngine;
using System.Collections;

public class FinalClockController : MonoBehaviour
{
    [Header("Big Clock")]
    public Transform bigClock;
    public float rotationSpeed = 180f;
    public float spinDuration = 3f;

    [Header("Final Key")]
    public GameObject finalKey;

    private bool activated = false;

    void Awake()
    {
        if (finalKey == null)
        {
            Debug.LogError("Final Key n'est pas assignée dans l'Inspector !");
            return;
        }
        finalKey.SetActive(false);
    }

    public void ActivateFinalClock()
    {
        if (activated) return;

        activated = true;
        StartCoroutine(ActivateSequence());
    }

    IEnumerator ActivateSequence()
    {
        Debug.Log("L'HORLOGE GÉANTE EST ACTIVÉE !");

        if (bigClock == null)
        {
            Debug.LogError("Big Clock n'est pas assignée !");
        }
        else
        {
            float elapsed = 0f;
            while (elapsed < spinDuration)
            {
                bigClock.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.Self);
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        if (finalKey != null)
        {
            finalKey.SetActive(true);
            Debug.Log("LA CLÉ FINALE EST APPARUE !");
        }
        else
        {
            Debug.LogError("FINAL KEY N'EST PAS ASSIGNÉE !");
        }
    }
}