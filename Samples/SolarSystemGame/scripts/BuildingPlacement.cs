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
            500,
            Faction.HUMANS,
            [(Resource.CREDITS, 500)],
            [],
            [(Resource.CREDITS, 500)]
        ),
        new Building(
            "Station",
            "assets/ships/humans/station.png",
            1000,
            Faction.HUMANS,
            [(Resource.CREDITS, 750)],
            [(Resource.CREDITS, 50)],
            [(Resource.FOOD, 100)]
        ),
        new Shipyard(
            "Shipyard",
            "assets/ships/humans/dreadnought.png",
            2500,
            Faction.HUMANS,
            [(Resource.CREDITS, 1000)],
            [],
            [],
            1
        ),
        new Turret(
            "Turret",
            "assets/ships/humans/frigate.png",
            500,
            Faction.HUMANS,
            [(Resource.CREDITS, 200)],
            [],
            [],
            15,
            0.5f,
            20
        ),
    ];

    int selectedIndex = 0;
    public Label currentIndexLabel;

    float tickCooldown = 1.0f;
    float tickNextFire = 0;

    List<Building> ActiveBuildings = new();

    public override void Update(double deltaTime)
    {
        base.Update(deltaTime);

        tickNextFire -= (float)deltaTime;

        // Check for click
        if (Input.IsMouseButtonPressed(MouseButton.Button1))
        {
            // Will place the building selected by the current index
            Place();
        }

        if (Input.IsKeyPressed(Keys.Right))
        {
            selectedIndex += 1;
        }
        else if (Input.IsKeyPressed(Keys.Left))
        {
            selectedIndex -= 1;
        }

        if (Input.IsKeyPressed(Keys.D1))
        {
            SpawnEnemyScout();
        }

        selectedIndex = Math.Clamp(selectedIndex, 0, Buildings.Count - 1);

        currentIndexLabel.Text = $"Selected: {Buildings[selectedIndex].Name}";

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
                        10,
                        1.25f,
                        10
                    );
                    ResourceManager.AddResource(Resource.CREDITS, -500);
                }
            }
        }

        // SpawnEnemyScout();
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
                2,
                0.35f,
                5
            );
        }
    }

    // TODO: Have a prebuilt base, with a few generators and a turret or two
    private void Place()
    {
        Vector3 mousePos = Input.GetMousePosition();
        Building building = null;

        if (Buildings[selectedIndex] is Shipyard)
        {
            building = new Shipyard((Shipyard)Buildings[selectedIndex]);
        }
        else if (Buildings[selectedIndex] is Turret)
        {
            building = new Turret((Turret)Buildings[selectedIndex]);
        }
        else
        {
            building = new(Buildings[selectedIndex]);
        }

        if (!building.BuildCost.All(cost => ResourceManager.GetResource(cost.Item1) >= cost.Item2))
        {
            // Can not place
            Log.Info($"Cannot afford {building.Name}");
            return;
        }

        building.BuildCost.ForEach(cost => ResourceManager.AddResource(cost.Item1, -cost.Item2));

        Actor buildingActor = new();
        Sprite sprite = new();
        buildingActor.AddComponent(sprite);

        buildingActor.AddComponent(building);
        world.AddActor(buildingActor);

        Spin spin = new();
        buildingActor.AddComponent(spin);
        spin.SpinSpeed = (float)new Random().NextDouble() * 100;

        mousePos.Z = 5;
        buildingActor.Transform.Position = Input.GetWorldCoordinatesFromScreen(mousePos);

        ActiveBuildings.Add(building);
        buildingActor.ActorName = building.Name;
    }
}
