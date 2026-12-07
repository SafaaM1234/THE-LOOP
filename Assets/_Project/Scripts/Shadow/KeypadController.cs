using TMPro;
using UnityEngine;

public sealed class KeypadController : MonoBehaviour
{
    [SerializeField] string correctCode = "4271";
    [SerializeField] TMP_Text display;
    [SerializeField] ChestController chest;
    string entry = "";
    public void PressDigit(int digit)
    {
        if (digit < 0 || digit > 9 || entry.Length >= 4) return;
        entry += digit;
        Refresh();
        if (entry.Length == 4)
        {
            if (entry == correctCode) chest.UnlockAndOpen();
            else { if (display) display.text = "Incorrect — réessayez"; entry = ""; }
        }
    }
    public void Clear() { entry = ""; Refresh(); }
    void Refresh() { if (display) display.text = entry.PadRight(4, '_'); }
    void Awake() { if (!display || !chest) Debug.LogError("KeypadController requires Display and Chest references.", this); }
}
