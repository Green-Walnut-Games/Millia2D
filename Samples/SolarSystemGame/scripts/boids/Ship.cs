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
    public ShipType ShipType { get; private set; }

    public Ship(BoidData boidData, int maxHealth, ShipType type)
    {
        BoidData = boidData;
        Health = new(maxHealth);
        ShipType = type;
    }

    public override void Load()
    {
        switch (ShipType)
        {
            case ShipType.HUMANBATTLECRUISER:
            {
                LaserModule laser = new(15, 1, 20);
                LaserModule laser2 = new(15, 1, 20);

                Actor.AddComponent(laser);
                Actor.AddComponent(laser2);

                Health = new(500);

                Actor.GetComponent<Sprite>().Texture = new("assets/ships/humans/battlecruiser.png");

                break;
            }

            case ShipType.HUMANMINER:
            {
                LaserModule miningLaser = new(1, 0.1f, 5);
                Actor.GetComponent<FactionComponent>().TargetFactions = [FactionType.ORE];

                BoidData data = BoidData;
                data.EnemyVisionRange = 9999f;
                data.AlignmentStrength = 0f;
                data.CohesionStrength = 0f;
                data.SeparationStrength = 10;
                data.SeparationRange = 10;
                BoidData = data;

                Actor.AddComponent(miningLaser);

                Actor.GetComponent<Sprite>().Texture = new("assets/ships/humans/miner.png");

                Health = new(50);
                break;
            }

            case ShipType.ALIENSCOUT:
            {
                BoidData alienData = new(2, 15, 10, 15, 5, 25f, 0, 0.125f, 0, 20, 25);
                LaserModule laser = new(4, 1, 10);
                Actor.GetComponent<FactionComponent>().TargetFactions = [FactionType.HUMANS];
                Actor.GetComponent<Sprite>().Texture = new("assets/ships/aliens/scout.png");

                Actor.GetComponent<Boid>().data = alienData;

                Actor.AddComponent(laser);

                Health = new(20);
                break;
            }

            default:
                {
                    LaserModule laser = new(5, 0.75f, 10);
                    Actor.AddComponent(laser);
                }

                break;
        }
    }
}
