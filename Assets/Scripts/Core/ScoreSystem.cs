using UnityEngine;

// Run-scoped score shared by every stage. The score survives scene loads, resets when a new
// run starts from the menu/level select, and is read by the HUD and the final settlement panel.
public static class ScoreSystem
{
    public static int Score { get; private set; }

    static bool runStarted;

    public static void EnsureRunStarted()
    {
        if (runStarted) return;
        Score = 0;
        runStarted = true;
    }

    public static void BeginRun()
    {
        Score = 0;
        runStarted = true;
    }

    public static void ResetRun()
    {
        Score = 0;
        runStarted = false;
    }

    public static void Add(int amount)
    {
        if (amount <= 0) return;
        EnsureRunStarted();
        Score += amount;
    }
}
