using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Inventory : MonoBehaviour
{
    public const string SmallKeyId = "SmallKey";
    public const string ExitKeyId = "ExitKey";

    public readonly Dictionary<string, int> Items = new Dictionary<string, int>();
    public event Action<string, int> ItemAdded;
    public event Action<string, int> ItemRemoved;

    public bool Has(string id) => Items.TryGetValue(id, out int count) && count > 0;

    public bool Add(string id, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(id) || amount <= 0) return false;
        Items.TryGetValue(id, out int count);
        Items[id] = count + amount;
        ItemAdded?.Invoke(id, amount);
        return true;
    }

    public bool Consume(string id)
    {
        if (!Has(id)) return false;
        if (--Items[id] <= 0) Items.Remove(id);
        ItemRemoved?.Invoke(id, 1);
        return true;
    }
}
