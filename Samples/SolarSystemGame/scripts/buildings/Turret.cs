using Millia2D;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class Turret : Building
{
    public LaserModule laser;
    public int Damage { get; set; }
    public float Cooldown { get; set; }
    public float MaxRange { get; set; }

    public Turret(Turret copy)
        : base(copy)
    {
        Damage = copy.Damage;
        Cooldown = copy.Cooldown;
        MaxRange = copy.MaxRange;

        laser = new(copy.Damage, copy.Cooldown, copy.MaxRange);
    }

    public Turret(
        string name,
        string imagePath,
        BuildingType buildingType,
        int maxHealth,
        FactionType faction,
        List<FactionType> targets,
        List<(Resource, int)> buildCost,
        List<(Resource, int)> inputs,
        List<(Resource, int)> outputs,
        int damage,
        float cooldown,
        float range
    )
        : base(
            name,
            imagePath,
            buildingType,
            maxHealth,
            faction,
            targets,
            buildCost,
            inputs,
            outputs
        )
    {
        Damage = damage;
        Cooldown = cooldown;
        MaxRange = range;

        laser = new(damage, cooldown, range);
    }

    public override void Preload()
    {
        base.Preload();

        if (Actor == null)
        {
            return;
        }

        Actor.AddComponent(laser);
    }

    public override void Update(double deltaTime)
    {
        RotateToTarget();
    }

    private void RotateToTarget()
    {
        if (laser == null || laser.currentTarget == null)
            return;

        Vector3 dirToTarget = laser.currentTarget.Transform.Position - Transform.Position;

        float radians = MathF.Atan2(dirToTarget.Y, dirToTarget.X);
        float deg = radians * (180f / MathF.PI);

        Transform.Rotation = new Vector3(0, 0, deg - 90);
    }
}
