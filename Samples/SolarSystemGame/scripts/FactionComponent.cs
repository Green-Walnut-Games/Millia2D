using Millia2D;

namespace SolarSystemGame;

public class FactionComponent : Component
{
    public Faction Faction { get; private set; }

    public FactionComponent(Faction faction)
    {
        Faction = faction;
    }
}
