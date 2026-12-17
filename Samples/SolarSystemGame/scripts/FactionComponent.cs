using Millia2D;

namespace SolarSystemGame;

public class FactionComponent : Component
{
    public FactionType Faction { get; private set; }
    public List<FactionType> TargetFactions { get; set; }

    public FactionComponent(FactionType faction, List<FactionType> targetFactions)
    {
        Faction = faction;
        TargetFactions = targetFactions;
    }
}
