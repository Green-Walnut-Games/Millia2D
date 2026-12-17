using System.Drawing;
using Millia2D;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class Shipyard : Building
{
    public float TimeToBuild { get; private set; }
    public ShipType TypeToProduce { get; private set; }

    public Shipyard(Shipyard copy)
        : base(copy)
    {
        TimeToBuild = copy.TimeToBuild;
        TypeToProduce = copy.TypeToProduce;
    }

    public Shipyard(
        string name,
        string imagePath,
        BuildingType buildingType,
        int maxHealth,
        FactionType faction,
        List<FactionType> targetFactions,
        List<(Resource, int)> buildCost,
        List<(Resource, int)> inputs,
        List<(Resource, int)> outputs,
        float timeToBuild,
        ShipType type
    )
        : base(
            name,
            imagePath,
            buildingType,
            maxHealth,
            faction,
            targetFactions,
            buildCost,
            inputs,
            outputs
        )
    {
        TimeToBuild = timeToBuild;
        TypeToProduce = type;
    }

    float nextFire = 0;

    public override void Update(double deltaTime)
    {
        base.Update(deltaTime);

        nextFire -= (float)Clock.DeltaTime;

        if (nextFire <= 0)
        {
            nextFire = TimeToBuild;
            WorkOnShip();
        }

        DrawProgressRings();
    }

    int segments = 30;
    int radius = 1;

    private void DrawProgressRings()
    {
        float healthRatio = Math.Clamp((float)(TimeToBuild - nextFire) / TimeToBuild, 0f, 1f);

        Vector3 center = Actor.Transform.Position;

        int segmentsToDraw = (int)MathF.Ceiling(healthRatio * segments);

        for (int i = 0; i < segmentsToDraw; i++)
        {
            float t0 = i / (float)segments;
            float t1 = MathF.Min((i + 1) / (float)segments, healthRatio);

            MilliaGame.Instance.DrawLine(
                PointOnRing(center, t0),
                PointOnRing(center, t1),
                Color.White
            );
        }
    }

    private Vector3 PointOnRing(Vector3 center, float t)
    {
        float angle = MathF.PI / 2 - t * MathF.Tau;
        return new Vector3(
            center.X + MathF.Cos(angle) * radius,
            center.Y + MathF.Sin(angle) * radius,
            center.Z
        );
    }

    private void WorkOnShip()
    {
        if (ResourceManager.GetResource(Resource.CREDITS) < 500)
        {
            return;
        }

        ShipManager.SpawnShip(
            Transform.Position,
            Boid.defaultBoidData,
            100,
            "assets/ships/humans/scout.png",
            FactionType.HUMANS,
            [FactionType.ALIENS],
            TypeToProduce
        );

        ResourceManager.AddResource(Resource.CREDITS, -500);
    }
}
