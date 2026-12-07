using UnityEngine;

/// <summary>Run-wide elapsed time that survives Single scene loads without a persistent manager object.</summary>
public static class GameSessionTimer
{
    static float startedAtRealtime;
    static bool hasStarted;

    public static bool HasStarted => hasStarted;
    public static float ElapsedSeconds => hasStarted ? Time.realtimeSinceStartup - startedAtRealtime : 0f;

    public static void BeginIfNeeded()
    {
        if (hasStarted) return;
        startedAtRealtime = Time.realtimeSinceStartup;
        hasStarted = true;
    }

    public static void Reset()
    {
        hasStarted = false;
        startedAtRealtime = 0f;
    }
}
