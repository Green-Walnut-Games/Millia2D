namespace SolarSystemGame;

public class Shipyard : Building
{
    public int ShipsPerTick { get; private set; }
    public ShipType TypeToProduce { get; private set; }

    public Shipyard(Shipyard copy)
        : base(copy)
    {
        ShipsPerTick = copy.ShipsPerTick;
        TypeToProduce = copy.TypeToProduce;
    }

    public Shipyard(
        string name,
        string imagePath,
        BuildingType buildingType,
        int maxHealth,
        Faction faction,
        List<(Resource, int)> buildCost,
        List<(Resource, int)> inputs,
        List<(Resource, int)> outputs,
        int shipsPerTick,
        ShipType type
    )
        : base(name, imagePath, buildingType, maxHealth, faction, buildCost, inputs, outputs)
    {
        ShipsPerTick = shipsPerTick;
        TypeToProduce = type;
    }
}
