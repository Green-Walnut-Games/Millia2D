using System.Drawing;
using Millia2D;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class LaserModule : Component
{
    public int Damage { get; set; } = 5;
    public float Cooldown { get; set; } = 0.95f;
    public float MaxRange { get; set; } = 5;

    float nextFire = 1;

    public LaserModule(int damage, float cooldown, float maxRange)
    {
        Damage = damage;
        Cooldown = cooldown;
        MaxRange = maxRange;

        nextFire = Cooldown;
    }

    public override void Update(double deltaTime)
    {
        nextFire -= (float)deltaTime;

        if (nextFire <= 0)
        {
            nextFire = Cooldown;
            Fire();
        }
    }

    public void Fire()
    {
        Transform closestEnemy = ShipManager
            .Boids.Where(x =>
                x.Actor.GetComponent<Ship>() != null
                && x.Actor.GetComponent<Ship>().Faction != null
                && x.Actor.GetComponent<Ship>().Faction != Actor.GetComponent<Ship>().Faction
            )
            .MinBy(boid => Vector3.Distance(Transform.Position, boid.Transform.Position));

        if (closestEnemy == null)
        {
            return;
        }

        if (Vector3.Distance(closestEnemy.Position, Transform.Position) > MaxRange)
        {
            return;
        }

        Color colorToShoot = Color.Green;

        if (Actor.GetComponent<Ship>().Faction == Faction.ALIENS)
        {
            colorToShoot = Color.Red;
        }

        MilliaGame.Instance.DrawLine(Transform.Position, closestEnemy.Position, colorToShoot, 0.1f);

        // Errors here
        closestEnemy.Actor.GetComponent<HealthComponent>().TakeDamage(Damage);
    }
}
