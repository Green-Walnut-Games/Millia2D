using Millia2D;
using Millia2D.Inputs;

namespace SolarSystemGame;

public class CameraController : Component
{
    float zoomSpeed = 5f;
    float minZoom = 10,
        maxZoom = 100;

    public override void Update(double deltaTime)
    {
        float finalZoom = Math.Clamp(
            MilliaGame.Instance.Window.GetRendererHeight()
                - (float)Input.GetMouseScrollAxis().Y
                    * zoomSpeed
                    * (MilliaGame.Instance.Window.GetRendererHeight() * 0.01f),
            minZoom,
            maxZoom
        );
        MilliaGame.Instance.Window.SetRendererHeight(finalZoom);
    }
}
