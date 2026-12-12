using UnityEngine;

/// <summary>Rotates the chest key while displayed and grants it when the chest has fully opened.</summary>
public sealed class ExitKeyPickup : MonoBehaviour
{
    [SerializeField, Min(0f)] float rotationSpeed = 90f;

    bool collected;

    void Update()
    {
        if (!collected)
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    public bool CollectAutomatically(Inventory inventory)
    {
        if (collected || !inventory) return false;

        bool alreadyOwned = inventory.Has(Inventory.ExitKeyId);
        if (!alreadyOwned && !inventory.Add(Inventory.ExitKeyId))
            return false;

        collected = true;

        if (!alreadyOwned)
            NotificationUI.Show("EXIT KEY COLLECTED!", "The door is now unlocked.");

        Destroy(gameObject);
        return true;
    }
}
