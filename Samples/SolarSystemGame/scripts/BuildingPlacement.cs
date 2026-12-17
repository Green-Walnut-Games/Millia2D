using System.Drawing;
using System.Text;
using Millia2D;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Rendering;
using Millia2D.UI;

namespace SolarSystemGame;

public class BuildingPlacement : Component
{
    Scene world;

    public BuildingPlacement(Scene world)
    {
        this.world = world;
    }

    // 1. Place the selected building on mouse click
    // 2. Take away resources
    List<Building> Buildings =
    [
        new Building(
            "Generator",
            "assets/ships/humans/torpedo.png",
            BuildingType.HUMANGENERATOR,
            500,
            Faction.HUMANS,
            [(Resource.CREDITS, 500)],
            [],
            [(Resource.CREDITS, 500)]
        ),
        new Building(
            "Station",
            "assets/ships/humans/station.png",
            BuildingType.HUMANSTATION,
            1000,
            Faction.HUMANS,
            [(Resource.CREDITS, 750)],
            [(Resource.CREDITS, 50)],
            [(Resource.FOOD, 100)]
        ),
        new Turret(
            "Turret",
            "assets/ships/humans/frigate.png",
            BuildingType.HUMANTURRET,
            500,
            Faction.HUMANS,
            [(Resource.CREDITS, 200)],
            [],
            [],
            15,
            0.5f,
            20
        ),
        new Shipyard(
            "Scout Shipyard",
            "assets/ships/humans/dreadnought.png",
            BuildingType.HUMANSHIPYARD,
            2500,
            Faction.HUMANS,
            [(Resource.CREDITS, 1000)],
            [],
            [],
            1,
            ShipType.HUMANSCOUT
        ),
        new Shipyard(
            "Battlecruiser Shipyard",
            "assets/ships/humans/dreadnought.png",
            BuildingType.HUMANSHIPYARD,
            2500,
            Faction.HUMANS,
            [(Resource.CREDITS, 1000)],
            [],
            [],
            1,
            ShipType.HUMANBATTLECRUISER
        ),
    ];

    int selectedIndex = 0;
    public Label currentIndexLabel;

    float tickCooldown = 1.0f;
    float tickNextFire = 0;

    public static List<Building> ActiveBuildings = new();

    public bool BuildMode = false;

    public float NearestStationRange = 25f;

    public override void Load()
    {
        base.Load();

        // Spawn base station and turret
        Place(1, new Vector3(26, 15), true);
        Place(0, new Vector3(25, 15), true);
        Place(2, new Vector3(27, 15), true);
    }

    public override void Update(double deltaTime)
    {
        base.Update(deltaTime);

        tickNextFire -= (float)deltaTime;

        // Check for click

        if (Input.IsKeyPressed(Keys.Right))
        {
            selectedIndex += 1;
        }
        else if (Input.IsKeyPressed(Keys.Left))
        {
            selectedIndex -= 1;
        }

        if (Input.IsKeyPressed(Keys.Tab))
        {
            BuildMode = !BuildMode;
        }

        if (BuildMode)
        {
            Vector3 mousePos = Input.GetMousePosition();
            Vector3 worldPos = Input.GetWorldCoordinatesFromScreen(mousePos);
            if (Input.IsMouseButtonPressed(MouseButton.Button1))
            {
                // Will place the building selected by the current index
                Place(selectedIndex, worldPos);
            }

            // Draw red/green line to nearest station
            Building nearest = FindNearestStation(worldPos);

            if (!IsInRangeOfNearestStation(worldPos))
            {
                MilliaGame.Instance.DrawLine(
                    nearest.Transform.Position,
                    worldPos,
                    Color.Red,
                    0.01f
                );
            }
            else
            {
                if (nearest == null)
                {
                    return;
                }

                MilliaGame.Instance.DrawLine(
                    nearest.Transform.Position,
                    worldPos,
                    Color.Green,
                    0.01f
                );
            }
        }

        selectedIndex = Math.Clamp(selectedIndex, 0, Buildings.Count - 1);

        StringBuilder str = new();
        str.AppendLine($"Building: {Buildings[selectedIndex].Name}");

        string costSummary = string.Join(
            ", ",
            Buildings[selectedIndex].BuildCost.Select(pair => $"{pair.Item1}: {pair.Item2}")
        );

        str.AppendLine($"Cost: {costSummary}");

        currentIndexLabel.Text = str.ToString();

        if (tickNextFire <= 0)
        {
            tickNextFire = tickCooldown;
            TickAllBuildings();
        }
    }

    private void TickAllBuildings()
    {
        foreach (var building in ActiveBuildings)
        {
            foreach (var res in building.ResourceInputs)
            {
                ResourceManager.AddResource(res.Item1, -res.Item2);
            }

            foreach (var res in building.ResourceOutputs)
            {
                ResourceManager.AddResource(res.Item1, res.Item2);
            }

            if (building is Shipyard)
            {
                Shipyard yard = (Shipyard)building;
                for (int i = 0; i < yard.ShipsPerTick; i++)
                {
                    if (ResourceManager.GetResource(Resource.CREDITS) < 500)
                    {
                        continue;
                    }

                    ShipManager.SpawnShip(
                        yard.Transform.Position,
                        Boid.defaultBoidData,
                        100,
                        "assets/ships/humans/scout.png",
                        Faction.HUMANS,
                        yard.TypeToProduce,
                        10,
                        1.25f,
                        10
                    );
                    ResourceManager.AddResource(Resource.CREDITS, -500);
                }
            }
        }

        SpawnEnemyScout();
    }

    private static void SpawnEnemyScout()
    {
        Random rnd = new();
        BoidData alienData = new(2, 15, 10, 15, 5, 25f, 0, 0.125f, 0, 20);

        for (int i = 0; i < 2; i++)
        {
            ShipManager.SpawnShip(
                new Vector3(
                    ((float)rnd.NextDouble() - 0.5f) * 100,
                    ((float)rnd.NextDouble() - 0.5f) * 100
                ),
                alienData,
                25,
                "assets/ships/aliens/scout.png",
                Faction.ALIENS,
                ShipType.ALIENSCOUT,
                2,
                0.35f,
                5
            );
        }
    }

    // TODO: Have a prebuilt base, with a few generators and a turret or two
    private void Place(int index, Vector3 worldPos, bool overrideAll = false)
    {
        // Check for all stations first, as you are only allowed to build inside stations
        if (!IsInRangeOfNearestStation(worldPos) && !overrideAll)
        {
            return;
        }

        Building building = null;

        if (Buildings[index] is Shipyard)
        {
            building = new Shipyard((Shipyard)Buildings[index]);
        }
        else if (Buildings[index] is Turret)
        {
            building = new Turret((Turret)Buildings[index]);
        }
        else
        {
            building = new(Buildings[index]);
        }

        if (
            !building.BuildCost.All(cost => ResourceManager.GetResource(cost.Item1) >= cost.Item2)
            && !overrideAll
        )
        {
            // Can not place
            Log.Info($"Cannot afford {building.Name}");
            return;
        }

        if (!overrideAll)
        {
            building.BuildCost.ForEach(cost =>
                ResourceManager.AddResource(cost.Item1, -cost.Item2)
            );
        }

        Actor buildingActor = new();
        Sprite sprite = new();
        buildingActor.AddComponent(sprite);

        Spin spin = new();
        buildingActor.AddComponent(spin);
        spin.SpinSpeed = (float)new Random().NextDouble() * 100;

        buildingActor.Transform.Position = worldPos;

        buildingActor.AddComponent(building);
        world.AddActor(buildingActor);

        ActiveBuildings.Add(building);
        buildingActor.ActorName = building.Name;
    }

    private Building FindNearestStation(Vector3 worldPos)
    {
        Building nearest = ActiveBuildings
            .Where(x => x.BuildingType == BuildingType.HUMANSTATION)
            .MinBy(x => Vector3.Distance(worldPos, x.Transform.Position));

        return nearest;
    }

    private bool IsInRangeOfNearestStation(Vector3 pos)
    {
        Building nearest = FindNearestStation(pos);

        if (nearest == null)
        {
            return true;
        }

        return Vector3.Distance(nearest.Transform.Position, pos) <= NearestStationRange;
    }
}
