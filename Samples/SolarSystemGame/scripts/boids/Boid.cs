using Millia2D;
using Millia2D.Inputs;
using Millia2D.Mathematics;

namespace SolarSystemGame;

/// <summary>
/// Each boid will be an individual in the flocking algorithm, and will be responsible for its own logic.
/// </summary>
public class Boid : Component
{
    public static BoidData defaultBoidData = new BoidData(
        2,
        5,
        6,
        100,
        7.5f,
        60f,
        10f,
        0.1f,
        0,
        10,
        150
    );
    public int id;
    HashSet<Transform> allBoids = new();

    public Vector3 velocity { get; private set; } = new();
    public BoidData data = new BoidData(2, 5, 6, 100, 7.5f, 60f, 10f, 0.1f, 0, 10, 150);

    Vector3 separation = new();
    Vector3 cohesion = new();
    Vector3 alignment = new();
    Vector3 toMouse = new();
    Vector3 nearestEnemyForce = new();

    public Boid(ref HashSet<Transform> boids, BoidData? newData = null)
    {
        allBoids = boids;

        if (newData != null)
        {
            data = (BoidData)newData;
        }
    }

    public override void PhysicsUpdate(double deltaTime)
    {
        Separation();
        Cohesion();
        Alignment();
        EdgeSteering();
        GoToNearestEnemy();

        Vector3 mouseWorldPos = Input.GetWorldCoordinatesFromScreen(Input.GetMousePosition());
        if (!float.IsNaN(mouseWorldPos.X) && Input.IsMouseButtonDown(MouseButton.Left))
        {
            if ((mouseWorldPos - Transform.Position).Magnitude() < 20)
                toMouse = mouseWorldPos - Transform.Position;
        }
        else
        {
            toMouse = Vector3.Zero();
        }

        Vector3 finalVelocity =
            separation * data.SeparationStrength
            + cohesion * data.CohesionStrength
            + alignment * data.AlignmentStrength
            + toMouse * data.ToMouseStrength
            + nearestEnemyForce * data.TargetFollowStrength;
        velocity +=
            finalVelocity * (float)deltaTime * 0.01f
            - new Vector3(velocity.X * data.Friction, velocity.Y * data.Friction);
        velocity = new Vector3(
            (float)Math.Clamp(velocity.X, -data.MaxSpeed, data.MaxSpeed),
            (float)Math.Clamp(velocity.Y, -data.MaxSpeed, data.MaxSpeed),
            0
        );

        Transform.Position += velocity;

        if (closestTarget == null)
        {
            RotateToVelocity();
        }
        else
        {
            RotateToTarget();
        }
    }

    private void RotateToTarget()
    {
        if (closestTarget == null)
            return;

        Vector3 dirToTarget = closestTarget.Transform.Position - Transform.Position;

        float radians = MathF.Atan2(dirToTarget.Y, dirToTarget.X);
        float deg = radians * (180f / MathF.PI);

        Transform.Rotation = new Vector3(0, 0, deg - 90);
    }

    private void RotateToVelocity()
    {
        if (velocity.Magnitude() < 0.0001f)
            return;

        float radians = MathF.Atan2(velocity.Y, velocity.X);
        float deg = radians * (180f / MathF.PI);

        Transform.Rotation = new Vector3(0, 0, deg - 90);
    }

    Vector3 dirToWall = new();

    // TODO: Rework this to steer away from the edge of the solar system instead of using the screen
    private void EdgeSteering()
    {
        float bounceVel = 0.05f;
        float maxRangeOutside = 100;

        float distanceToLeft = Math.Abs(Transform.Position.X - -maxRangeOutside);
        float distanceToRight = Math.Abs(Transform.Position.X - maxRangeOutside);
        float distanceToTop = Math.Abs(Transform.Position.Y - maxRangeOutside);
        float distanceToBottom = Math.Abs(Transform.Position.Y - -maxRangeOutside);

        dirToWall = Vector3.Zero();

        if (distanceToLeft < 10)
        {
            velocity += new Vector3(bounceVel / Math.Max(distanceToLeft, 0.01f), 0);
            dirToWall.X = -distanceToLeft;
        }
        else if (distanceToRight < 10)
        {
            velocity += new Vector3(-bounceVel / Math.Max(distanceToRight, 0.01f), 0);
            dirToWall.X = distanceToRight;
        }

        if (distanceToBottom < 10)
        {
            velocity += new Vector3(0, bounceVel / Math.Max(distanceToBottom, 0.01f));
            dirToWall.Y = -distanceToBottom;
        }
        else if (distanceToTop < 10)
        {
            velocity += new Vector3(0, -bounceVel / Math.Max(distanceToTop, 0.01f));
            dirToWall.Y = distanceToTop;
        }
    }

    private List<Transform> GetNearbyBoids(float range)
    {
        return allBoids
            .Where(boid => Vector3.Distance(boid.Position, Transform.Position) < range)
            .Where(boid =>
                boid.Actor.GetComponent<FactionComponent>().Faction
                == Actor.GetComponent<FactionComponent>().Faction
            )
            .Where(x => x != Transform)
            .ToList();
    }

    private void Separation()
    {
        // Negative sum of all vectors between bi and bj in the visible radius
        Vector3 sum = new();

        foreach (Transform visibleBoid in GetNearbyBoids(data.SeparationRange))
        {
            sum +=
                (visibleBoid.Position - Transform.Position)
                / (float)Vector3.Distance(visibleBoid.Position, Transform.Position);
        }

        separation = -sum;
    }

    private void Cohesion()
    {
        var nearbyBoids = GetNearbyBoids(data.CohesionRange);
        Vector3 sum = new();
        // Vector between center of flock and self
        foreach (Vector3 pos in nearbyBoids.Select(x => x.Position))
        {
            sum += pos;
        }

        if (nearbyBoids.Count > 1)
            sum /= nearbyBoids.Count;

        cohesion = sum - Transform.Position;
    }

    private void Alignment()
    {
        var nearbyBoids = GetNearbyBoids(data.AlignmentRange);
        Vector3 sum = new();

        foreach (Vector3 pos in nearbyBoids.Select(x => x.Actor.GetComponent<Boid>().velocity))
        {
            sum += pos;
        }

        if (nearbyBoids.Count > 1)
            sum /= nearbyBoids.Count;

        alignment = sum - velocity;
    }

    Transform closestTarget;

    private void GoToNearestEnemy()
    {
        FactionComponent myFaction = Actor.GetComponent<FactionComponent>();
        List<Transform> allEnemies = ShipManager
            .Health.Where(x =>
                x != null
                && x.Actor != null
                && x.Actor.GetComponent<FactionComponent>() != null
                && myFaction.TargetFactions.Contains(
                    x.Actor.GetComponent<FactionComponent>().Faction
                )
            )
            .Select(x => x.Transform)
            .ToList();

        closestTarget = allEnemies.MinBy(x =>
            Vector3.Distance(x.Transform.Position, Transform.Position)
        );

        // if (Actor.GetComponent<FactionComponent>().Faction == FactionType.HUMANS)
        // {
        //     MilliaGame.Instance.DrawLine(
        //         Transform.Position,
        //         closestTarget.Transform.Position,
        //         Color.White,
        //         0.1f
        //     );
        // }

        if (closestTarget == null)
        {
            nearestEnemyForce = Vector3.Zero();
            return;
        }

        if (
            Vector3.Distance(closestTarget.Transform.Position, Transform.Position)
            > data.EnemyVisionRange
        )
        {
            closestTarget = null;
            nearestEnemyForce = Vector3.Zero();
            return;
        }

        nearestEnemyForce = closestTarget.Transform.Position - Transform.Position;
    }
}
