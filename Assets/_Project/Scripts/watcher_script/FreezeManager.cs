using UnityEngine;

public class FreezeManager : MonoBehaviour
{
    public static bool IsFrozen = false;

    private bool isFrozen = false;

    void Start()
    {
        IsFrozen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleFreeze();
        }
    }

    void ToggleFreeze()
    {
        isFrozen = !isFrozen;
        IsFrozen = isFrozen;

        if (isFrozen)
        {
            Debug.Log("Clocks Frozen!");
        }
        else
        {
            Debug.Log("Clocks Moving Again!");
        }
    }

    void OnDestroy()
    {
        IsFrozen = false;
    }
}