using Millia2D;
using Millia2D.Mathematics;
using Millia2D.UI;

namespace SolarSystemGame;

public class EnemyBuilding : Component
{
    // Hold its own resources
    // Pick expansion space
    // Near Asteroids
    // Check it's not too close to player buildings

    BuildingPlacement placement;

    public EnemyBuilding(BuildingPlacement placement)
    {
        this.placement = placement;
    }

    Random rnd = new();

    Building AlienGenerator = new Building(
        "Alien Generator",
        "assets/ships/aliens/torpedo.png",
        BuildingType.ALIENGENERATOR,
        75,
        FactionType.ALIENS,
        [FactionType.HUMANS],
        [(Resource.CREDITS, 50)],
        [],
        [(Resource.CREDITS, 9)]
    );
    Building AlienTurret = new Turret(
        "Alien Turret",
        "assets/ships/aliens/alien_turret.png",
        BuildingType.ALIENTURRET,
        125,
        FactionType.ALIENS,
        [FactionType.HUMANS],
        [(Resource.CREDITS, 25)],
        [],
        [],
        6,
        0.25f,
        20f
    );
    Building AlienStation = new Building(
        "Alien Station",
        "assets/ships/aliens/alien_station.png",
        BuildingType.ALIENSTATION,
        500,
        FactionType.ALIENS,
        [FactionType.HUMANS],
        [(Resource.CREDITS, 100)],
        [(Resource.CREDITS, 10)],
        [(Resource.FOOD, 15)]
    );
    Building AlienShipyard = new Shipyard(
        "Alien Shipyard",
        "assets/ships/aliens/dreadnought.png",
        BuildingType.ALIENSHIPYARD,
        350,
        FactionType.ALIENS,
        [FactionType.HUMANS],
        [(Resource.CREDITS, 150)],
        [(Resource.CREDITS, 10)],
        [(Resource.FOOD, 15)],
        3,
        ShipType.ALIENSCOUT
    );

    Label deficit = null;

    public override void Load()
    {
        base.Load();

        Actor deficitsActor = new();
        deficit = new();
        deficitsActor.AddComponent(deficit);
        deficit.Anchor = SolarSystemGenerator.UIAnchor.BOTTOMRIGHT;
        deficit.PositionOffset = new(0, -deficit.Height);
        deficit.Text = "";
        Actor.Scene.AddActor(deficitsActor);

        // Load base at random position in the system:
        Vector3 startPos = new(-25, -15);

        placement.Place(AlienStation, startPos, true);

        placement.Place(AlienGenerator, startPos + GetRandomOffset(4), true);
        placement.Place(AlienGenerator, startPos + GetRandomOffset(4), true);
        placement.Place(AlienGenerator, startPos + GetRandomOffset(4), true);
        placement.Place(AlienGenerator, startPos + GetRandomOffset(4), true);

        placement.Place(AlienTurret, startPos + GetRandomOffset(10), true);
        placement.Place(AlienTurret, startPos + GetRandomOffset(10), true);
        placement.Place(AlienTurret, startPos + GetRandomOffset(10), true);

        placement.Place(AlienShipyard, startPos + GetRandomOffset(4), true);

        // Starting resources
        Resources.Enemy.AddResource(Resource.CREDITS, 500);
        Resources.Enemy.AddResource(Resource.FOOD, 100);
    }

    private Vector3 GetRandomOffset(float multiplier = 1)
    {
        return new Vector3(
            (float)(rnd.NextDouble() - 0.5f) * multiplier,
            (float)(rnd.NextDouble() - 0.5f) * multiplier
        );
    }

    // AI logic:
    // - check for any deficits in resources
    //      - build appropriate building once necessary resources are in
    // - check number of turrets
    //      - should be at least 3 for each station
    // - check number of generators
    //      - shoul be at least 5 for each station
    // - check shipyards
    //      - should be at least 2 per station
    // - check number of stations
    //      - should be station once turrets generators and shipyards are built

    float buildCooldown = 3;
    float nextBuild = 1;

    public override void Update(double deltaTime)
    {
        base.Update(deltaTime);

        nextBuild -= (float)deltaTime;

        if (nextBuild <= 0)
        {
            nextBuild = buildCooldown;

            BuildNext();

            lastResources = new(Resources.Enemy.Resources);
        }

        UpdateDeficits(Clock.DeltaTime);
    }

    Dictionary<Resource, int> lastResources = new();
    Dictionary<Resource, int> resourceDeficitSurplus = new();

    private void BuildNext()
    {
        List<Building> stations = BuildingPlacement
            .ActiveBuildings.Where(b => b.BuildingType == BuildingType.ALIENSTATION)
            .ToList();

        Log.Info(
            $"AI: stations={stations.Count} gens={Count(BuildingType.ALIENGENERATOR)} "
                + $"turrets={Count(BuildingType.ALIENTURRET)} yards={Count(BuildingType.ALIENSHIPYARD)} "
                + $"credits={Resources.Enemy.Resources.GetValueOrDefault(Resource.CREDITS)}"
        );

        if (stations.Count == 0)
            return;

        int s = stations.Count;

        (Building prefab, BuildingType type, int perStation)[] priorities =
        {
            (AlienGenerator, BuildingType.ALIENGENERATOR, 4),
            (AlienTurret, BuildingType.ALIENTURRET, 3),
            (AlienShipyard, BuildingType.ALIENSHIPYARD, 1),
        };

        foreach (var p in priorities)
        {
            if (Count(p.type) >= p.perStation * s)
                continue;

            if (CanAfford(p.prefab))
                TryPlaceNear(p.prefab, stations, minDist: 4f, maxDist: 10f, spacing: 3f);

            return; // either built it or saving up for it
        }

        // Base is complete, so expand
        const int ExpandReserve = 200;
        if (
            Resources.Enemy.Resources.TryGetValue(Resource.CREDITS, out int credits)
            && credits >= ExpandReserve
            && CanAfford(AlienStation)
        )
        {
            TryPlaceNear(AlienStation, stations, minDist: 25f, maxDist: 35f, spacing: 20f);
        }
    }

    private bool TryPlaceNear(
        Building prefab,
        List<Building> stations,
        float minDist,
        float maxDist,
        float spacing
    )
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Log.Info($"AI Trying to place {prefab.Name} attempt {attempt}");
            Building anchor = stations[rnd.Next(stations.Count)];
            float angle = (float)(rnd.NextDouble() * MathF.Tau);
            float dist = minDist + (float)rnd.NextDouble() * (maxDist - minDist);

            Vector3 pos =
                anchor.Transform.Position
                + new Vector3(MathF.Cos(angle) * dist, MathF.Sin(angle) * dist);

            bool isFreeToPlace = !BuildingPlacement.ActiveBuildings.Any(b =>
                Vector3.Distance(b.Transform.Position, pos) < spacing
            );

            if (isFreeToPlace)
            {
                Log.Info($"AI placing {prefab.BuildingType} at {pos}");
                return placement.Place(prefab, pos);
            }
        }
        return false;
    }

    private double sampleTimer;
    private const double SampleInterval = 1.0;

    private void UpdateDeficits(double deltaTime) // call from Update
    {
        sampleTimer += deltaTime;
        if (sampleTimer < SampleInterval)
            return;

        float elapsed = (float)sampleTimer;
        sampleTimer = 0;

        resourceDeficitSurplus.Clear();

        foreach (var pair in Resources.Enemy.Resources)
        {
            if (lastResources.TryGetValue(pair.Key, out int last))
                resourceDeficitSurplus[pair.Key] = (int)((pair.Value - last) / elapsed);
            else
                resourceDeficitSurplus[pair.Key] = 0;

            lastResources[pair.Key] = pair.Value;
        }

        PrintDeficits();
    }

    private void PrintDeficits()
    {
        string final = "";
        final += $"(NB: {MathF.Round(nextBuild, 2)} Enemy deficits:\n";
        foreach (var pair in resourceDeficitSurplus)
        {
            final += $"{pair.Key}: {pair.Value} ";
        }
        deficit.Text = final;
    }

    private int Count(BuildingType type) =>
        BuildingPlacement.ActiveBuildings.Count(b => b.BuildingType == type);

    private bool CanAfford(Building b)
    {
        // Adapt "Cost" to whatever your Building calls its cost list
        foreach (var (resource, amount) in b.BuildCost)
        {
            if (!Resources.Enemy.Resources.TryGetValue(resource, out int have) || have < amount)
                return false;
        }
        return true;
    }
}
