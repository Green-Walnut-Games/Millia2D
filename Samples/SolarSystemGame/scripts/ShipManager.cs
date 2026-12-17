using Millia2D;
using Millia2D.Mathematics;
using Millia2D.Rendering;

namespace SolarSystemGame;

public class ShipManager
{
    public static HashSet<Transform> Boids = new();
    public static HashSet<HealthComponent> Health = new();

    public static Scene MainScene;

    public static Actor SpawnAsteroid(Vector3 startPos, int maxHealth, string texture)
    {
        Actor actor = new("Asteroid");

        Sprite spr = new();
        spr.Texture = new(texture);

        HealthComponent health = new(maxHealth);
        health.OnDie += (Transform) =>
        {
            Resources.Player.AddResource(Resource.ORE, maxHealth / 10);
        };

        FactionComponent faction = new(FactionType.ORE, []);

        actor.AddComponent(spr);
        actor.AddComponent(health);
        actor.AddComponent(faction);

        actor.Transform.Position = startPos;

        MainScene.AddActor(actor);

        return actor;
    }

    public static void SpawnShip(
        Vector3 startPos,
        BoidData boidData,
        int maxHealth,
        string texture,
        FactionType faction,
        List<FactionType> targetFactions,
        ShipType type
    )
    {
        Actor boidActor = new();
        Boid boid = new(ref Boids);
        boidActor.AddComponent(boid);

        boidActor.Transform.Position = startPos;

        Sprite boidSprite = new();
        boidSprite.Texture = new(texture);
        boidActor.AddComponent(boidSprite);

        HealthComponent health = new(maxHealth);
        boidActor.AddComponent(health);

        FactionComponent factionComp = new(faction, targetFactions);
        boidActor.AddComponent(factionComp);

        Ship ship = new(boidData, maxHealth, type);
        boidActor.AddComponent(ship);
        boid.data = boidData;

        health.OnDie += (tr) =>
        {
            Boids.Remove(tr);
            if (factionComp.Faction == FactionType.ALIENS)
            {
                Resources.Player.AddResource(Resource.CREDITS, 50);
            }
        };

        MainScene.AddActor(boidActor);
        Boids.Add(boidActor.Transform);
    }
}
