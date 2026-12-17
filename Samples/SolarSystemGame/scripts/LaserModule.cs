using System.Drawing;
using Millia2D;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class LaserModule : Component
{
    public int Damage { get; set; } = 5;
    public float Cooldown { get; set; } = 1f;
    public float MaxRange { get; set; } = 5;

    float nextFire = 1;

    public LaserModule()
    {
        nextFire = Cooldown;
    }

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

    public Transform currentTarget { get; private set; }

    public void Fire()
    {
        var myFaction = Actor.GetComponent<FactionComponent>();

        // Figure out if laser modules should alternate.

        List<LaserModule> otherLasers = Actor
            .GetComponents<LaserModule>()
            .Where(laser => laser != null && laser != this)
            .ToList();

        var candidates = ShipManager
            .Health.Where(health =>
                health != null
                && health.Transform != null
                && health.Actor != null
                && health.Actor.GetComponent<FactionComponent>() is { Faction: var targetFaction }
                && targetFaction != null
                && myFaction.TargetFactions.Contains(targetFaction)
                && health.Actor.GetComponent<HealthComponent>() != null
            )
            .ToList();

        var untargetedCandidates = candidates
            .Where(health => !otherLasers.Any(laser => laser.currentTarget == health.Transform))
            .ToList();

        var pool = untargetedCandidates.Count > 0 ? untargetedCandidates : candidates;

        currentTarget = pool.MinBy(health =>
            Vector3.Distance(Transform.Position, health.Transform.Position)
        )?.Transform;

        if (currentTarget == null)
        {
            return;
        }

        if (Vector3.Distance(currentTarget.Position, Transform.Position) > MaxRange)
        {
            currentTarget = null;
            return;
        }

        Color colorToShoot = Color.Green;

        if (Actor.GetComponent<FactionComponent>().Faction == FactionType.ALIENS)
        {
            colorToShoot = Color.Red;
        }

        MilliaGame.Instance.DrawLine(
            Transform.Position,
            currentTarget.Position,
            colorToShoot,
            0.1f
        );

        // Errors here
        currentTarget.Actor.GetComponent<HealthComponent>().TakeDamage(Damage);
    }
}
