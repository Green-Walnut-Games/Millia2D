using System.Drawing;
using Millia2D;
using Millia2D.Animation;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Rendering;

namespace SolarSystemGame;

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
                ((float)rnd.NextDouble() - 0.5f) * 25,
                ((float)rnd.NextDouble() - 0.5f) * 25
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
