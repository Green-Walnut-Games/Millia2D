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
            [(Resource.CREDITS, 100)],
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
            [],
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

    Actor winActor;
    Label winLabel;

    public override void Preload()
    {
        base.Preload();

        winActor = new();
        winLabel = new();
        winLabel.Anchor = SolarSystemGenerator.UIAnchor.CENTER;
        winActor.AddComponent(winLabel);
        winActor.Active = false;

        Actor.Scene.AddActor(winActor);
    }

    public override void Load()
    {
        base.Load();

        // Spawn base station and turret
        Place(Buildings[1], new Vector3(26, 15), true);
        Place(Buildings[0], new Vector3(25, 15), true);
        Place(Buildings[2], new Vector3(27, 15), true);
    }

    private void CheckWinCondition()
    {
        // if all enemy structures are dead, you win
        // if all friendly structures are dead, you lose

        if (ActiveBuildings.Count(x => x.Faction.Faction == FactionType.HUMANS) == 0)
        {
            // you have lost
            winActor.Active = true;
            winLabel.Text = "You have lost!";
        }
        else if (ActiveBuildings.Count(x => x.Faction.Faction == FactionType.ALIENS) == 0)
        {
            // you have won
            winActor.Active = true;
            winLabel.Text = "You have won!";
        }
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
                if (IsInRangeOfNearest(worldPos, BuildingType.HUMANSTATION, NearestStationRange))
                {
                    // Will place the building selected by the current index
                    Place(Buildings[selectedIndex], worldPos);
                }
            }

            // Draw red/green line to nearest station
            Building nearest = FindNearest(worldPos, BuildingType.HUMANSTATION);

            if (!IsInRangeOfNearest(worldPos, BuildingType.HUMANSTATION, NearestStationRange))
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

        CheckWinCondition();
    }

    private void TickAllBuildings()
    {
        // Run ticks for human buildings
        foreach (
            var building in ActiveBuildings.Where(x =>
                x.Actor.GetComponent<FactionComponent>().Faction == FactionType.HUMANS
            )
        )
        {
            foreach (var res in building.ResourceInputs)
            {
                Resources.Player.AddResource(res.Item1, -res.Item2);
            }

            foreach (var res in building.ResourceOutputs)
            {
                Resources.Player.AddResource(res.Item1, res.Item2);
            }
        }

        // Run ticks for alien buildings
        foreach (
            var building in ActiveBuildings.Where(x =>
                x.Actor.GetComponent<FactionComponent>().Faction == FactionType.ALIENS
            )
        )
        {
            foreach (var res in building.ResourceInputs)
            {
                Resources.Enemy.AddResource(res.Item1, -res.Item2);
            }

            foreach (var res in building.ResourceOutputs)
            {
                Resources.Enemy.AddResource(res.Item1, res.Item2);
            }
        }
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
    public bool Place(Building buildingToPlace, Vector3 worldPos, bool overrideAll = false)
    {
        // Check for all stations first, as you are only allowed to build inside stations

        Building building = null;

        if (buildingToPlace is Shipyard)
        {
            building = new Shipyard((Shipyard)buildingToPlace);
        }
        else if (buildingToPlace is Turret)
        {
            building = new Turret((Turret)buildingToPlace);
        }
        else
        {
            building = new(buildingToPlace);
        }

        if (
            !building.BuildCost.All(cost => Resources.Player.GetResource(cost.Item1) >= cost.Item2)
            && !overrideAll
        )
        {
            // Can not place
            Log.Info($"Cannot afford {building.Name}");
            return false;
        }

        if (!overrideAll)
        {
            if (building.Faction.Faction == FactionType.HUMANS)
            {
                building.BuildCost.ForEach(cost =>
                    Resources.Player.AddResource(cost.Item1, -cost.Item2)
                );
            }
            else
            {
                building.BuildCost.ForEach(cost =>
                    Resources.Enemy.AddResource(cost.Item1, -cost.Item2)
                );
            }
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

        return true;
    }

    public Building FindNearest(Vector3 worldPos, BuildingType type)
    {
        Building nearest = ActiveBuildings
            .Where(x => x.BuildingType == type)
            .MinBy(x => Vector3.Distance(worldPos, x.Transform.Position));

        return nearest;
    }

    public bool IsInRangeOfNearest(Vector3 pos, BuildingType type, float range)
    {
        Building nearest = FindNearest(pos, type);

        if (nearest == null)
        {
            return true;
        }

        return Vector3.Distance(nearest.Transform.Position, pos) <= range;
    }
}
