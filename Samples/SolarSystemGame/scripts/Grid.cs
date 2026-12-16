using System.Drawing;
using Millia2D;
using Millia2D.Inputs;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class Grid : Component
{
    float lineGaps = 25f;
    Color lineColor;

    public override void Load()
    {
        lineColor = Color.FromArgb(40, Color.Gray);
    }

    public override void Update(double deltaTime)
    {
        // Figure out edges of screen so only drawing borders that are visible and no overdrawing
        Vector3 topLeft = Input.GetWorldCoordinatesFromScreen(new Vector3(0, 0));
        Vector3 topRight = Input.GetWorldCoordinatesFromScreen(
            new Vector3(MilliaGame.Instance.Window.WindowWidth, 0)
        );
        Vector3 botLeft = Input.GetWorldCoordinatesFromScreen(
            new Vector3(0, MilliaGame.Instance.Window.WindowHeight)
        );
        Vector3 botRight = Input.GetWorldCoordinatesFromScreen(
            new Vector3(
                MilliaGame.Instance.Window.WindowWidth,
                MilliaGame.Instance.Window.WindowHeight
            )
        );

        float minX = MathF.Min(MathF.Min(topLeft.X, topRight.X), MathF.Min(botLeft.X, botRight.X));
        float maxX = MathF.Max(MathF.Max(topLeft.X, topRight.X), MathF.Max(botLeft.X, botRight.X));
        float minY = MathF.Min(MathF.Min(topLeft.Y, topRight.Y), MathF.Min(botLeft.Y, botRight.Y));
        float maxY = MathF.Max(MathF.Max(topLeft.Y, topRight.Y), MathF.Max(botLeft.Y, botRight.Y));

        int firstX = (int)MathF.Ceiling(minX / lineGaps);
        int lastX = (int)MathF.Ceiling(maxX / lineGaps);
        int firstY = (int)MathF.Ceiling(minY / lineGaps);
        int lastY = (int)MathF.Ceiling(maxY / lineGaps);

        for (int x = firstX; x < lastX; x++)
        {
            MilliaGame.Instance.DrawLine(
                new Vector3(x * lineGaps, minY),
                new Vector3(x * lineGaps, maxY),
                lineColor,
                0.01f
            );
        }

        for (int y = firstY; y < lastY; y++)
        {
            MilliaGame.Instance.DrawLine(
                new Vector3(minX, y * lineGaps),
                new Vector3(maxX, y * lineGaps),
                lineColor,
                0.001f
            );
        }
    }
}
