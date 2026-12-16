namespace Millia2D;

public static class Clock
{
    /// <summary>
    /// Total elapsed time since the start of the game.
    /// </summary>
    public static double ElapsedTime { get; internal set; }

    /// <summary>
    /// Time scale of the game loop. 0 would pause the game, 2 would speed up the game 2x.
    /// </summary>
    private static double _timeScale = 1.0f;

    public static double TimeScale
    {
        get => _timeScale;
        set => _timeScale = Math.Max(0, value);
    }

    /// <summary>
    /// Time designated for physics updates.
    /// eg. default: 0.2 means physics updates run at 50Hz, whilst framerate can go up or down.
    /// </summary>
    public static double PhysicsUpdateTime { get; set; } = 0.02;

    public static double UnscaledDeltaTime { get; internal set; }
    public static double DeltaTime { get; internal set; }

    public static double StepDeltaTime { get; set; } = 1.0 / 60.0;
    private static bool stepRequested;

    public static void RequestStep() => stepRequested = true;

    /// <summary>
    /// Responsible for incrementing global time counter with the frame time.
    /// </summary>
    /// <param name="realDeltaTime"></param>
    public static void Tick(double realDeltaTime)
    {
        UnscaledDeltaTime = realDeltaTime;

        if (stepRequested)
        {
            DeltaTime = StepDeltaTime;
            stepRequested = false;
        }
        else
        {
            DeltaTime = realDeltaTime * _timeScale;
        }

        ElapsedTime += DeltaTime;
    }
}
