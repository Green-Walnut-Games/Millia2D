using Millia2D;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Rendering;

namespace SolarSystemGame;

public class CameraController : Component
{
    float zoomSpeed = 5f;
    float minZoom = 10;
    float maxZoom = 500;
    float moveSpeed = 10f;

    public override void Update(double deltaTime)
    {
        float shiftMultiplier = Input.IsKeyDown(Keys.LeftShift) ? 5 : 1;
        float finalZoom = Math.Clamp(
            MilliaGame.Instance.Window.GetRendererHeight()
                - (float)Input.GetMouseScrollAxis().Y
                    * zoomSpeed
                    * (MilliaGame.Instance.Window.GetRendererHeight() * 0.01f),
            minZoom,
            maxZoom
        );
        MilliaGame.Instance.Window.SetRendererHeight(finalZoom);

        float xMove = (float)Input.GetAxis("Horizontal");
        float yMove = (float)Input.GetAxis("Vertical");

        Camera.Position +=
            new Vector3(xMove, yMove, 0)
            * moveSpeed
            * (float)Clock.UnscaledDeltaTime
            * shiftMultiplier;

        if (Input.IsKeyPressed(Keys.Space))
        {
            Clock.TimeScale = Clock.TimeScale == 1 ? 0 : 1;
        }

        if (Input.IsKeyPressed(Keys.KeyPadAdd))
        {
            Clock.TimeScale += 0.1f;
        }

        if (Input.IsKeyPressed(Keys.KeyPadSubtract))
        {
            Clock.TimeScale -= 0.1f;
        }

        if (Input.IsKeyPressed(Keys.KeyPadEnter))
        {
            Clock.RequestStep();
        }
    }
}
