using System.Drawing;
using Millia2D;
using Millia2D.Animation;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Rendering;

public class SolarSystemGame : MilliaGame
{
    public HashSet<Transform> Boids = new();

    public override void Init()
    {
        base.Init();

        Input.DefineAxis("Vertical", Keys.W, Keys.S);
        Input.DefineAxis("Horizontal", Keys.D, Keys.A);

        Window.SetBackgroundColor(Color.Black);

        Scene world = new("Solar System");

        Actor planet = new();
        Sprite planetSprite = new();
        // planetSprite.Texture = new("assets/planet_spritesheet.png");

        SpriteSheet sheet = new("assets/big_planet_sheet_60x2.png", 100, 100);
        Animation planetIdle = new(sheet.LoadedTextures);
        planetIdle.Length = 10f;
        planetIdle.Loop = true;

        Animator anim = new(planetIdle, planetSprite);
        planet.AddComponent(planetSprite);
        planet.AddComponent(anim);

        planet.Transform.Rotation = new(0, 0, 180);
        planet.Transform.Scale = new(4, 4, 4);
        planet.Transform.Position = new(0, 0, -50);

        Window.SetRendererHeight(50);

        Random rnd = new();

        // Set up boids here.
        int numberOfBoids = 100;

        for (int i = 0; i < numberOfBoids; i++)
        {
            Actor boidActor = new();
            Boid boid = new(ref Boids);
            boidActor.AddComponent(boid);
            boid.id = i;

            boidActor.Transform.Position += new Vector3(
                ((float)rnd.NextDouble() - 0.5f) * 15,
                ((float)rnd.NextDouble() - 0.5f) * 15
            );

            Sprite boidSprite = new();
            Texture texture = new("assets/ship.png");
            boidSprite.Texture = texture;
            boidActor.AddComponent(boidSprite);

            world.AddActor(boidActor);
            Boids.Add(boidActor.Transform);
        }

        CameraController camera = new();
        planet.AddComponent(camera);

        world.AddActor(planet);
        AddScene(world);
    }
}

public class CameraController : Component
{
    float zoomSpeed = 5f;
    float moveSpeed = 0.01f;

    public override void Update(double deltaTime)
    {
        MilliaGame.Instance.Window.SetRendererHeight(
            MilliaGame.Instance.Window.GetRendererHeight()
                - (float)Input.GetMouseScrollAxis().Y
                    * zoomSpeed
                    * (MilliaGame.Instance.Window.GetRendererHeight() * 0.01f)
        );

        float xMove = (float)Input.GetAxis("Horizontal");
        float yMove = (float)Input.GetAxis("Vertical");

        Camera.Position += new Vector3(xMove, yMove, 0) * moveSpeed;
    }
}

/// <summary>
/// Each boid will be an individual in the flocking algorithm, and will be responsible for its own logic.
/// </summary>
public class Boid : Component
{
    public int id;
    HashSet<Transform> allBoids = new();

    public Vector3 velocity { get; private set; } = new();
    public float separationRange = 2f;
    public float cohesionRange = 5f;
    public float alignmentRange = 6f;

    Vector3 separation = new();
    float separationStrength = 100f;
    Vector3 cohesion = new();
    float cohesionStrength = 7.5f;
    Vector3 alignment = new();
    float alignmentStrength = 60f;
    Vector3 toMouse = new();
    float toMouseStrength = 10f;
    float maxSpeed = 0.1f;
    float friction = 0f;

    // Screen borders
    float topEdge;
    float bottomEdge;
    float leftEdge;
    float rightEdge;

    public Boid(ref HashSet<Transform> boids)
    {
        allBoids = boids;
    }

    public override void PhysicsUpdate(double deltaTime)
    {
        SetScreenEdges();

        Separation();
        Cohesion();
        Alignment();
        EdgeSteering();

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
            separation * separationStrength
            + cohesion * cohesionStrength
            + alignment * alignmentStrength
            + toMouse * toMouseStrength;
        velocity +=
            finalVelocity * (float)deltaTime * 0.01f
            - new Vector3(velocity.X * friction, velocity.Y * friction);
        velocity = new Vector3(
            (float)Math.Clamp(velocity.X, -maxSpeed, maxSpeed),
            (float)Math.Clamp(velocity.Y, -maxSpeed, maxSpeed),
            0
        );

        Transform.Position += velocity;

        RotateToVelocity();
    }

    public override void Update(double deltaTime)
    {
        MilliaGame.Instance.DrawLine(
            Transform.Position,
            Transform.Position + velocity * 10,
            Color.Green
        );
        // MilliaGame.Instance.DrawLine(Transform.Position, Transform.Position + dirToWall, Color.Red);
        // MilliaGame.Instance.DrawLine(
        //     Transform.Position,
        //     Transform.Position + separation,
        //     Color.BlueViolet
        // );
        // MilliaGame.Instance.DrawLine(
        //     Transform.Position,
        //     Transform.Position + cohesion,
        //     Color.Yellow
        // );
        // MilliaGame.Instance.DrawLine(
        //     Transform.Position,
        //     Transform.Position + alignment * 10,
        //     Color.Green
        // );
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

        float distanceToLeft = Math.Abs(Transform.Position.X - leftEdge);
        float distanceToRight = Math.Abs(Transform.Position.X - rightEdge);
        float distanceToTop = Math.Abs(Transform.Position.Y - topEdge);
        float distanceToBottom = Math.Abs(Transform.Position.Y - bottomEdge);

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

    private void SetScreenEdges()
    {
        Vector3 windowSize = new(
            MilliaGame.Instance.Window.WindowWidth,
            MilliaGame.Instance.Window.WindowHeight
        );

        Vector3 topLeft = Input.GetWorldCoordinatesFromScreen(new Vector3(0, 0));
        Vector3 bottomRight = Input.GetWorldCoordinatesFromScreen(
            new Vector3(windowSize.X, windowSize.Y)
        );

        leftEdge = topLeft.X;
        topEdge = topLeft.Y;
        bottomEdge = bottomRight.Y;
        rightEdge = bottomRight.X;
    }

    private List<Transform> GetNearbyBoids(float range)
    {
        return allBoids
            .Where(boid => Vector3.Distance(boid.Position, Transform.Position) < range)
            .Where(x => x != Transform)
            .ToList();
    }

    private void Separation()
    {
        // Negative sum of all vectors between bi and bj in the visible radius
        Vector3 sum = new();

        foreach (Transform visibleBoid in GetNearbyBoids(separationRange))
        {
            sum +=
                (visibleBoid.Position - Transform.Position)
                / (float)Vector3.Distance(visibleBoid.Position, Transform.Position);
        }

        separation = -sum;
    }

    private void Cohesion()
    {
        var nearbyBoids = GetNearbyBoids(cohesionRange);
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
        var nearbyBoids = GetNearbyBoids(alignmentRange);
        Vector3 sum = new();

        foreach (Vector3 pos in nearbyBoids.Select(x => x.Actor.GetComponent<Boid>().velocity))
        {
            sum += pos;
        }

        if (nearbyBoids.Count > 1)
            sum /= nearbyBoids.Count;

        alignment = sum - velocity;
    }
}
