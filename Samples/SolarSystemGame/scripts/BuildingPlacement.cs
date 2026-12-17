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
            50,
            FactionType.HUMANS,
            [FactionType.ALIENS],
            [(Resource.CREDITS, 50)],
            [],
            [(Resource.CREDITS, 7)]
        ),
        new Building(
            "Station",
            "assets/ships/humans/station.png",
            BuildingType.HUMANSTATION,
            100,
            FactionType.HUMANS,
            [FactionType.ALIENS],
            [(Resource.CREDITS, 125)],
            [(Resource.CREDITS, 5)],
            [(Resource.FOOD, 10)]
        ),
        new Turret(
            "Turret",
            "assets/ships/humans/frigate.png",
            BuildingType.HUMANTURRET,
            50,
            FactionType.HUMANS,
            [FactionType.ALIENS],
            [(Resource.CREDITS, 20)],
            [],
            [],
            15,
            0.5f,
            20
        ),
        new Shipyard(
            "Miner",
            "assets/ships/humans/miner.png",
            BuildingType.HUMANSHIPYARD,
            50,
            FactionType.HUMANS,
            [FactionType.ORE],
            [(Resource.CREDITS, 300)],
            [],
            [(Resource.ORE, 10)],
            5,
            ShipType.HUMANMINER
        ),
        new Shipyard(
            "Scout Shipyard",
            "assets/ships/humans/dreadnought.png",
            BuildingType.HUMANSHIPYARD,
            250,
            FactionType.HUMANS,
            [FactionType.ALIENS],
            [(Resource.CREDITS, 100)],
            [],
            [],
            5,
            ShipType.HUMANSCOUT
        ),
        new Shipyard(
            "Battlecruiser Shipyard",
            "assets/ships/humans/dreadnought.png",
            BuildingType.HUMANSHIPYARD,
            250,
            FactionType.HUMANS,
            [FactionType.ALIENS],
            [(Resource.CREDITS, 100), (Resource.ORE, 50)],
            [],
            [],
            30,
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
        }

        SpawnEnemyScout();
    }

    private static void SpawnEnemyScout()
    {
        Random rnd = new();
        BoidData alienData = new(2, 15, 10, 15, 5, 25f, 0, 0.125f, 0, 20, 25);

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
                FactionType.ALIENS,
                new List<FactionType>([FactionType.HUMANS]),
                ShipType.ALIENSCOUT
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
