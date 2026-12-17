using System.Drawing;
using Millia2D.Rendering;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Millia2D.Windowing;

public class Window
{
    internal OTKWindow otk_Window;

    public float WindowWidth => otk_Window.ClientSize.X;
    public float WindowHeight => otk_Window.ClientSize.Y;

    public Window(int width, int height, string title)
    {
        otk_Window = new(
            GameWindowSettings.Default,
            new NativeWindowSettings() { ClientSize = (width, height), Title = title }
        );
    }

    public bool IsKeyPressed(Keys key)
    {
        return otk_Window.KeyboardState.IsKeyDown(key);
    }

    public void Close()
    {
        otk_Window.Dispose();
        otk_Window.Close();
    }

    /// <summary>
    /// Sets the camera height. Min 1 and Max 1000
    /// </summary>
    /// <param name="height"></param>
    public void SetRendererHeight(float height)
    {
        Math.Clamp(height, 1, 1000);
        Renderer.gameHeight = height;
    }

    public float GetRendererHeight()
    {
        return Renderer.gameHeight;
    }

    public void SetBackgroundColor(Color color)
    {
        otk_Window.SetBackgroundColor(color);
    }

    public void SetFullscreen()
    {
        otk_Window.MakeFullscreen(otk_Window.CurrentMonitor.Handle);
    }

    public void SetWindowed()
    {
        otk_Window.WindowState = OpenTK.Windowing.Common.WindowState.Minimized;
    }
}
