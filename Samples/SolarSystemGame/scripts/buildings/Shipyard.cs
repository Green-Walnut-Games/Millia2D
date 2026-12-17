namespace SolarSystemGame;

public class Shipyard : Building
{
    public int ShipsPerTick { get; private set; }

    public Shipyard(Shipyard copy)
        : base(copy)
    {
        ShipsPerTick = copy.ShipsPerTick;
    }

    public Shipyard(
        string name,
        string imagePath,
        int maxHealth,
        Faction faction,
        List<(Resource, int)> buildCost,
        List<(Resource, int)> inputs,
        List<(Resource, int)> outputs,
        int shipsPerTick
    )
        : base(name, imagePath, maxHealth, faction, buildCost, inputs, outputs)
    {
        ShipsPerTick = shipsPerTick;
    }
}
