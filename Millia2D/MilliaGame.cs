using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("tests")]

namespace Millia2D;

using System.Drawing;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Profiling;
using Millia2D.Rendering;
using OpenTK.Windowing.Common;
using Windowing;

public class MilliaGame
{
    public static MilliaGame? Instance { get; private set; }

    public Window Window { get; private set; }

    internal Renderer Renderer { get; private set; }
    internal UIRenderer UIRenderer { get; private set; }

    public List<Scene> LoadedScenes { get; private set; } = new();

    // Constructor used for unit tests
    internal MilliaGame()
    {
        Instance = this;
        Log.Init();

        Init();
        Preload();
        Load();
    }

    public MilliaGame(int width = 800, int height = 600, string title = "Millia2D Game")
    {
        Log.Init();

        Instance = this;
        Window = new Window(width, height, title);

        Renderer = new();
        UIRenderer = new();
        UIRenderer.Init();

        Init();

        Renderer.OnLoad();
        UIRenderer.OnLoad();

        using (Window.otk_Window)
        {
            Window.otk_Window.UpdateFrame += UpdateFrame;
            Window.otk_Window.Run();

            Preload();
            Load();
        }

        Unload();

        CleanupGame();
    }

    public virtual void Unload() { }

    private void CleanupGame()
    {
        Log.Info(Profiler.Report());
    }

    public virtual void Init() { }

    public void AddScene(Scene scene)
    {
        if (!scene.hasStarted)
        {
            scene.Preload();
            scene.Load();
            scene.hasStarted = true;
        }
        LoadedScenes.Add(scene);
    }

    public void RemoveScene(Scene scene)
    {
        LoadedScenes.Remove(scene);
    }

    internal void Preload()
    {
        for (int i = 0; i < LoadedScenes.Count; i++)
        {
            if (LoadedScenes[i].hasStarted)
                continue;
            LoadedScenes[i].Preload();
        }
    }

    internal void Load()
    {
        for (int i = 0; i < LoadedScenes.Count; i++)
        {
            if (LoadedScenes[i].hasStarted)
                continue;
            LoadedScenes[i].Load();
        }
    }

    internal void PhysicsUpdate(double deltaTime)
    {
        for (int i = 0; i < LoadedScenes.Count; i++)
        {
            LoadedScenes[i].PhysicsUpdate(deltaTime);
        }
    }

    internal void Update(double deltaTime)
    {
        for (int i = 0; i < LoadedScenes.Count; i++)
        {
            LoadedScenes[i].Update(deltaTime);
        }
    }

    internal void LateUpdate(double deltaTime)
    {
        for (int i = 0; i < LoadedScenes.Count; i++)
        {
            LoadedScenes[i].LateUpdate(deltaTime);
        }
    }

    double lastPhysicsTime = 0;

    internal void UpdateFrame(FrameEventArgs eventArgs)
    {
        if (Renderer != null)
        {
            Renderer.ClearDebugDrawLines();
        }

        Clock.IncrementTimer(eventArgs.Time);

        if (Window != null)
        {
            Input.OnRenderFrame(eventArgs);
        }

        // Handle physics update
        // If more than physics update time has elapsed, we need to run a physics update
        if (
            lastPhysicsTime == 0
            || Clock.totalElapsedTime - lastPhysicsTime >= Clock.PhysicsUpdateTime
        )
        {
            // If time elapsed is more than the physics update time, we update by the difference.
            // This means that if a long time passes between updating physics, when we do get to updating it,
            // we update it by however much time had passed.
            double physicsDeltaTime = Clock.totalElapsedTime - lastPhysicsTime;
            double physicsTime = Profiler.MeasureTime(() => PhysicsUpdate(physicsDeltaTime));
            Log.LiveMeasurementEngine("Physics time", physicsTime);

            lastPhysicsTime = Clock.totalElapsedTime;
        }

        Profiler.AddFrameTimeValue((float)eventArgs.Time);

        Update(eventArgs.Time);
        LateUpdate(eventArgs.Time);
    }

    public void LoadFontFromFile(string path)
    {
        UIRenderer.LoadFontFromFile(path);
    }

    public void DrawLine(Vector3 start, Vector3 end, Color color, float time = 0.1f)
    {
        Renderer.AddDrawLineQueue(start, end, time, color);
    }
}
