using UnityEngine;

// Run-scoped lives. One life = one full HUD health bar. Starts at three and gains one after
// every cleared stage; reaching zero opens the death screen.
public static class RunProgress
{
    public const int StartingLives = 3;

    public static int Lives { get; private set; } = StartingLives;

    static bool runStarted;

    public static void EnsureRunStarted()
    {
        if (runStarted) return;
        Lives = StartingLives;
        runStarted = true;
    }

    public static void BeginRun()
    {
        Lives = StartingLives;
        runStarted = true;
    }

    public static void AddLife()
    {
        EnsureRunStarted();
        Lives++;
    }

    public static int LoseLife()
    {
        EnsureRunStarted();
        Lives = Mathf.Max(0, Lives - 1);
        return Lives;
    }

    public static void ResetRun()
    {
        Lives = StartingLives;
        runStarted = false;
    }
}
