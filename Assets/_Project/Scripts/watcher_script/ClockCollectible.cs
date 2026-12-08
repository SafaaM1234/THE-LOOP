
using UnityEngine;

public class ClockCollectible : MonoBehaviour
{
    [Header("Special Clock")]
    public bool containsKey = false;

    private bool collected = false;

    public void Collect()
    {
        if (collected)
            return;

        if (ClockCollectionManager.Instance == null)
        {
            Debug.LogError("ClockCollectionManager introuvable!");
            return;
        }

        collected = true;

        Debug.Log("Clock collected!");

        if (containsKey)
        {
            Debug.Log("KEY FOUND!");

            ClockCollectionManager.Instance.ShowKeyMessage();
        }

        ClockCollectionManager.Instance.CollectClock();

        Destroy(gameObject);
    }
}
