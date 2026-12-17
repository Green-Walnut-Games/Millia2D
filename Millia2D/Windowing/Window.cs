using System.Drawing;
using Millia2D.Rendering;
using OpenTK.Windowing.Desktop;

namespace Millia2D.Windowing;

public class Window
{
    internal OTKWindow otk_Window;

    /// <summary>
    /// Return window width.
    /// </summary>
    public float WindowWidth => otk_Window.ClientSize.X;

    /// <summary>
    /// Return window height.
    /// </summary>
    public float WindowHeight => otk_Window.ClientSize.Y;

    /// <summary>
    /// Creates a new window with a specific width, height, and title.
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="title"></param>
    public Window(int width, int height, string title)
    {
        otk_Window = new(
            GameWindowSettings.Default,
            new NativeWindowSettings() { ClientSize = (width, height), Title = title }
        );
    }

    /// <summary>
    /// Cleanly dispose of Window.
    /// </summary>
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

    /// <summary>
    /// Returns the height of the renderer
    /// - how much the camera can see vertically, in world units.
    /// </summary>
    /// <returns></returns>
    public float GetRendererHeight()
    {
        return Renderer.gameHeight;
    }

    /// <summary>
    /// Sets the background color of the camera.
    /// </summary>
    /// <param name="color"></param>
    public void SetBackgroundColor(Color color)
    {
        otk_Window.SetBackgroundColor(color);
    }

    /// <summary>
    /// Sets the window to be fullscreen.
    /// </summary>
    public void SetFullscreen()
    {
        otk_Window.MakeFullscreen(otk_Window.CurrentMonitor.Handle);
    }

    /// <summary>
    /// Sets the window to be windowed.
    /// </summary>
    public void SetWindowed()
    {
        otk_Window.WindowState = OpenTK.Windowing.Common.WindowState.Minimized;
    }
}
