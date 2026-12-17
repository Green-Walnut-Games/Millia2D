using Millia2D;
using Millia2D.Mathematics;
using Millia2D.Rendering;

namespace SolarSystemGame;

public class ShipManager
{
    public static HashSet<Transform> Boids = new();
    public static HashSet<HealthComponent> Health = new();

    public static Scene MainScene;

    public static void SpawnShip(
        Vector3 startPos,
        BoidData boidData,
        int maxHealth,
        string texture,
        Faction faction,
        ShipType type,
        int damage = 5,
        float cooldown = 1,
        float maxRange = 5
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

        FactionComponent factionComp = new(faction);
        boidActor.AddComponent(factionComp);

        Ship ship = new(boidData, maxHealth, damage, cooldown, maxRange, type);
        boidActor.AddComponent(ship);
        boid.data = boidData;

        health.OnDie += (tr) =>
        {
            Boids.Remove(tr);
            if (factionComp.Faction == Faction.ALIENS)
            {
                ResourceManager.AddResource(Resource.CREDITS, 50);
            }
        };

        MainScene.AddActor(boidActor);
        Boids.Add(boidActor.Transform);
    }
}
