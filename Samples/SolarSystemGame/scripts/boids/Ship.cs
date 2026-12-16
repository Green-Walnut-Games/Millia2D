using Millia2D;
using Millia2D.Attributes;
using Millia2D.Rendering;

namespace SolarSystemGame;

[
    RequireComponent(typeof(Boid)),
    RequireComponent(typeof(HealthComponent)),
    RequireComponent(typeof(Sprite))
]
public class Ship : Component
{
    public Boid Boid { get; private set; }
    public BoidData BoidData { get; set; }
    public HealthComponent Health { get; private set; }
    public Faction Faction { get; private set; }
    public int Damage { get; set; }
    public float Cooldown { get; set; }
    public float MaxRange { get; set; }

    public Ship(
        BoidData boidData,
        int maxHealth,
        Faction faction,
        int damage,
        float cooldown,
        float maxRange
    )
    {
        BoidData = boidData;
        Health = new(maxHealth);
        Faction = faction;
        Damage = damage;
        Cooldown = cooldown;
        MaxRange = maxRange;
    }

    public override void Load()
    {
        LaserModule laser = new(Damage, Cooldown, MaxRange);
        Actor.AddComponent(laser);
    }
}
