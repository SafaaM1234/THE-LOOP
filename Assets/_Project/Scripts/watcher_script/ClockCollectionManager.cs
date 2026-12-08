
using UnityEngine;
using TMPro;
using System.Collections;

public class ClockCollectionManager : MonoBehaviour
{
    public static ClockCollectionManager Instance;

    [Header("Collection")]
    public int totalClocks = 8;

    [Header("UI")]
    public TMP_Text counterText;
    public TMP_Text messageText;

    [Header("Earthquake")]
    public EarthquakeManager earthquakeManager;

    [Header("Final Clock")]
    public FinalClockController finalClockController;

    [Header("Dog Companion")]
    public GameObject dog;

    private int collectedClocks = 0;
    private bool earthquakeStarted = false;
    private bool keyFound = false;

    private Coroutine messageCoroutine;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateCounter();

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }

        if (dog != null)
        {
            dog.SetActive(false);
        }
    }

    public void CollectClock()
    {
        if (collectedClocks >= totalClocks)
            return;

        collectedClocks++;

        Debug.Log("Collected: " + collectedClocks + " / " + totalClocks);

        UpdateCounter();

        // Earthquake starts after 5 clocks
        if (collectedClocks >= 5 && !earthquakeStarted)
        {
            earthquakeStarted = true;
            StartEarthquake();
        }

        // All clocks collected
        if (collectedClocks >= totalClocks)
        {
            AllClocksCollected();
        }
    }

    void UpdateCounter()
    {
        if (counterText != null)
        {
            counterText.text =
                "HORLOGES : " + collectedClocks + " / " + totalClocks;
        }
    }

    public void ShowKeyMessage()
    {
        if (keyFound)
            return;

        keyFound = true;

        ShowMessage("CONGRATS! KEY FOUND!");

        // Show the dog
        if (dog != null)
        {
            dog.SetActive(true);

            DogFollower follower = dog.GetComponent<DogFollower>();

            if (follower != null)
            {
                follower.StartFollowing();
            }
            else
            {
                Debug.LogError("DogFollower component is missing!");
            }
        }
        else
        {
            Debug.LogError("Dog is not assigned in Inspector!");
        }
    }

    void ShowMessage(string text)
    {
        if (messageText == null)
            return;

        messageText.text = text;
        messageText.gameObject.SetActive(true);

        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(HideMessage());
    }

    IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(3f);

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }

        messageCoroutine = null;
    }

    void StartEarthquake()
    {
        Debug.Log("EARTHQUAKE STARTED!");

        if (earthquakeManager != null)
        {
            earthquakeManager.StartEarthquake();
        }
        else
        {
            Debug.LogError("EarthquakeManager is not assigned!");
        }
    }

    void AllClocksCollected()
    {
        Debug.Log("ALL CLOCKS COLLECTED!");

        if (finalClockController != null)
        {
            finalClockController.ActivateFinalClock();
        }
        else
        {
            Debug.LogError("FinalClockController is not assigned!");
        }
    }
}
