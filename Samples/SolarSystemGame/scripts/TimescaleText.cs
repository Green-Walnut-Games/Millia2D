using Millia2D;
using Millia2D.UI;

namespace SolarSystemGame;

public class TimescaleText : Component
{
    public Label label;

    public override void Update(double deltaTime)
    {
        label.Text =
            $"Timescale: {MathF.Round((float)Clock.TimeScale, 2)} Elapsed time: {MathF.Round((float)Clock.ElapsedTime, 2)}";
    }
}
