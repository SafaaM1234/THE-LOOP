using System.Collections;
using UnityEngine;

public sealed class ChestController : MonoBehaviour
{
    [SerializeField] Transform lid;
    [SerializeField] GameObject exitKey;
    Quaternion closed;
    InteractionState state = InteractionState.Locked;
    void Awake()
    {
        if (!lid || !exitKey) { Debug.LogError("ChestController requires Lid and ExitKey references.", this); return; }
        closed = lid.localRotation; exitKey.SetActive(false);
    }
    public void UnlockAndOpen() { if (state != InteractionState.Locked) return; state = InteractionState.Opening; StartCoroutine(Open()); }
    IEnumerator Open()
    {
        Quaternion target = closed * Quaternion.Euler(-70, 0, 0);
        float t = 0;
        while (t < 1f) { t += Time.deltaTime; lid.localRotation = Quaternion.Slerp(closed, target, t); yield return null; }
        lid.localRotation = target; state = InteractionState.Open; exitKey.SetActive(true);
    }
}
