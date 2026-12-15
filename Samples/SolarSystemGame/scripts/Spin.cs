using Millia2D;

namespace SolarSystemGame;

public class Spin : Component
{
    public float SpinSpeed { get; set; }

    public override void Update(double deltaTime)
    {
        Transform.Rotation.Z += SpinSpeed * (float)deltaTime;
    }
}
