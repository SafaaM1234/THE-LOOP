using System.Collections;
using UnityEngine;

public sealed class KeypadTerminal : MonoBehaviour, IInteractable
{
    [Header("Code")]
    [SerializeField] private string correctCode = "4271";

    [Header("Chest")]
    [SerializeField] private ChestController chest;

    private static readonly Color ErrorColor = new Color(1f, 0.35f, 0.35f, 1f);

    private KeypadUI ui;
    private string entered = "";
    private bool solved;
    private Interactor activeInteractor;

    public string Prompt => solved ? "" : "Press E to enter code";

    private void Awake()
    {
        if (string.IsNullOrEmpty(correctCode) || correctCode.Length != 4 || !IsFourDigitCode(correctCode))
            Debug.LogError("KeypadTerminal: 'correctCode' must contain exactly four digits.", this);
        if (chest == null)
            chest = FindFirstObjectByType<ChestController>();

        ui = GetComponent<KeypadUI>();
        if (!ui) ui = gameObject.AddComponent<KeypadUI>();
        ui.DigitPressed += OnDigitPressed;
        ui.ClearPressed += OnClearPressed;
        ui.CloseRequested += Close;
    }

    private void OnDestroy()
    {
        if (!ui) return;
        ui.DigitPressed -= OnDigitPressed;
        ui.ClearPressed -= OnClearPressed;
        ui.CloseRequested -= Close;
    }

    public void SetChestController(ChestController chestController)
    {
        if (chestController) chest = chestController;
    }

    public void Interact(Interactor who)
    {
        if (solved || ui.IsOpen) return;

        activeInteractor = who;

        entered = "";
        ui.SetDigits(entered);
        ui.ClearMessage();
        ui.Show();

        if (activeInteractor) activeInteractor.SetControls(false);
    }

    private void OnDigitPressed(int digit)
    {
        if (solved || string.IsNullOrEmpty(correctCode) || entered.Length >= correctCode.Length) return;

        entered += digit.ToString();
        ui.SetDigits(entered);
        ui.ClearMessage();

        if (entered.Length == correctCode.Length)
            CheckCode();
    }

    private void OnClearPressed()
    {
        if (solved) return;

        entered = "";
        ui.SetDigits(entered);
        ui.ClearMessage();
    }

    private void CheckCode()
    {
        if (entered == correctCode)
        {
            if (!chest || !chest.UnlockAndOpen())
            {
                ui.ShowMessage("CHEST UNAVAILABLE", ErrorColor);
                return;
            }

            StartCoroutine(GrantAccess());
            return;
        }

        entered = "";
        ui.SetDigits(entered);
        ui.ShowMessage("INCORRECT CODE", ErrorColor);
    }

    IEnumerator GrantAccess()
    {
        solved = true;
        ui.ShowMessage("ACCESS GRANTED", new Color(0.8f, 0.68f, 0.45f, 1f));
        yield return new WaitForSecondsRealtime(0.65f);
        Close();
    }

    static bool IsFourDigitCode(string code)
    {
        for (int i = 0; i < code.Length; i++)
            if (code[i] < '0' || code[i] > '9') return false;
        return true;
    }

    private void Close()
    {
        if (!ui.IsOpen) return;

        ui.Hide();

        if (activeInteractor) activeInteractor.SetControls(true);
        activeInteractor = null;
    }
}
