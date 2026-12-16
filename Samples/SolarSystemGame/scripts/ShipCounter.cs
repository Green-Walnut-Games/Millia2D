using Millia2D;
using Millia2D.UI;

namespace SolarSystemGame;

public class ShipCounter : Component
{
    public Label shipCountLabel;

    public override void Update(double deltaTime)
    {
        int humans = ShipManager.Boids.Count(b =>
            b.Actor.GetComponent<Ship>().Faction == Faction.HUMANS
        );
        int aliens = ShipManager.Boids.Count(b =>
            b.Actor.GetComponent<Ship>().Faction == Faction.ALIENS
        );
        shipCountLabel.Text = $"Humans: {humans} Aliens: {aliens}";
    }
}
