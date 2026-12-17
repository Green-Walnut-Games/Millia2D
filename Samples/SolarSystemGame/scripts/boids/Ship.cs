using Millia2D;
using Millia2D.Attributes;
using Millia2D.Rendering;

namespace SolarSystemGame;

[
    RequireComponent(typeof(Boid)),
    RequireComponent(typeof(HealthComponent)),
    RequireComponent(typeof(Sprite)),
    RequireComponent(typeof(FactionComponent))
]
public class Ship : Component
{
    public Boid Boid { get; private set; }
    public BoidData BoidData { get; set; }
    public HealthComponent Health { get; private set; }
    public int Damage { get; set; }
    public float Cooldown { get; set; }
    public float MaxRange { get; set; }
    public ShipType ShipType { get; private set; }

    public Ship(
        BoidData boidData,
        int maxHealth,
        int damage,
        float cooldown,
        float maxRange,
        ShipType type
    )
    {
        BoidData = boidData;
        Health = new(maxHealth);
        Damage = damage;
        Cooldown = cooldown;
        MaxRange = maxRange;
        ShipType = type;
    }

    public override void Load()
    {
        switch (ShipType)
        {
            case ShipType.HUMANBATTLECRUISER:
                LaserModule laser = new(Damage, Cooldown, MaxRange);
                LaserModule laser2 = new(Damage, Cooldown, MaxRange);

                Actor.AddComponent(laser);
                Actor.AddComponent(laser2);

                Health = new(500);

                Actor.GetComponent<Sprite>().Texture = new("assets/ships/humans/battlecruiser.png");

                break;
            default:
                laser = new(Damage, Cooldown, MaxRange);
                Actor.AddComponent(laser);
                break;
        }
    }
}
