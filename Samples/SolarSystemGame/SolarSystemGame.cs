using System.Drawing;
using Millia2D;
using Millia2D.Animation;
using Millia2D.Inputs;
using Millia2D.Mathematics;
using Millia2D.Rendering;
using Millia2D.UI;

namespace SolarSystemGame;

public class SolarSystemGame : MilliaGame
{
    Scene world = new("Solar System");

    List<(Resource, int)> StartingResources = [(Resource.CREDITS, 500)];

    public override void Init()
    {
        base.Init();

        Window.SetRendererHeight(50);
        Input.DefineAxis("Vertical", Keys.W, Keys.S);
        Input.DefineAxis("Horizontal", Keys.D, Keys.A);

        Window.SetBackgroundColor(Color.Black);

        SetupWorld();

        foreach (var pair in StartingResources)
        {
            Resources.Player.AddResource(pair.Item1, pair.Item2);
        }
    }

    private void SetupWorld()
    {
        Actor playerControls = new();

        BuildingPlacement placement = new(world);
        playerControls.AddComponent(placement);

        EnemyBuilding enemyBuilding = new(placement);
        playerControls.AddComponent(enemyBuilding);

        Actor selectedLabelActor = new();
        Label selectedBuildingLabel = new();
        placement.currentIndexLabel = selectedBuildingLabel;
        selectedLabelActor.AddComponent(selectedBuildingLabel);
        selectedBuildingLabel.PositionOffset.Y = 25;

        CameraController camera = new();
        playerControls.AddComponent(camera);

        ResourcesUI ui = new();
        playerControls.AddComponent(ui);

        Actor enemyResourcesActor = new("Enemy resources");
        EnemyResourcesUI enemyUI = new();
        Label enemyResourceLabel = new();
        enemyUI.resourcesLabel = enemyResourceLabel;
        enemyResourceLabel.Anchor = SolarSystemGenerator.UIAnchor.BOTTOMRIGHT;
        enemyResourcesActor.AddComponent(enemyUI);
        enemyResourcesActor.AddComponent(enemyResourceLabel);

        Grid grid = new();
        playerControls.AddComponent(grid);

        Label resourceLabel = new();
        playerControls.AddComponent(resourceLabel);
        ui.resourcesLabel = resourceLabel;

        Actor shipsActor = new();
        Label shipsLabel = new();
        shipsLabel.Anchor = SolarSystemGenerator.UIAnchor.TOPCENTER;
        ShipCounter counter = new();
        shipsActor.AddComponent(shipsLabel);
        shipsActor.AddComponent(counter);
        counter.shipCountLabel = shipsLabel;

        Actor timeScale = new();
        Label timeLabel = new();
        timeLabel.Anchor = SolarSystemGenerator.UIAnchor.BOTTOMLEFT;
        TimescaleText tsText = new();
        tsText.label = timeLabel;
        timeScale.AddComponent(tsText);
        timeScale.AddComponent(timeLabel);

        ShipManager.MainScene = world;

        SpawnEarth();
        SpawnSun();
        SpawnAsteroids();

        world.AddActor(playerControls);
        world.AddActor(selectedLabelActor);
        world.AddActor(shipsActor);
        world.AddActor(timeScale);
        world.AddActor(enemyResourcesActor);
        AddScene(world);
    }

    // This will spawn planets, main world, etc.
    private void SpawnEarth()
    {
        Actor planet = new();
        Sprite planetSprite = new();

        SpriteSheet sheet = new("assets/earth.png", 100, 100);
        Animation planetIdle = new(sheet.LoadedTextures) { Length = 10f, Loop = true };

        Animator anim = new(planetIdle, planetSprite);
        planet.AddComponent(planetSprite);
        planet.AddComponent(anim);

        planet.Transform.Rotation = new(0, 0, 180);
        planet.Transform.Scale = new(4, 4, 4);
        planet.Transform.Position = new(50, 70, -50);

        world.AddActor(planet);
    }

    private void SpawnSun()
    {
        Actor sun = new();
        Sprite sunSprite = new();

        SpriteSheet sheet = new("assets/sun.png", 200, 200);
        Animation planetIdle = new(sheet.LoadedTextures) { Length = 10f, Loop = true };

        Animator anim = new(planetIdle, sunSprite);
        sun.AddComponent(sunSprite);
        sun.AddComponent(anim);

        sun.Transform.Rotation = new(0, 0, 180);
        sun.Transform.Scale = new(16, 16, 16);
        sun.Transform.Position = new(0, 0, -100);

        world.AddActor(sun);
    }

    private void SpawnAsteroids()
    {
        int count = 100;

        float innerRadius = 50f;
        float outerRadius = 80;
        float minScale = 0.5f;
        float maxScale = 2.0f;
        float zDepth = 0f;

        Random rnd = new();

        for (int i = 0; i < count; i++)
        {
            int randToTen = (int)MathF.Ceiling((float)rnd.NextDouble() * 10f);
            string texturePath = $"assets/asteroids/asteroid_{randToTen}.png";

            float angle = rnd.NextSingle() * MathF.Tau; // 0 to 2*PI

            float t = rnd.NextSingle();
            float radius = MathF.Sqrt(
                innerRadius * innerRadius
                    + t * (outerRadius * outerRadius - innerRadius * innerRadius)
            );

            float x = MathF.Cos(angle) * radius;
            float y = MathF.Sin(angle) * radius;
            float scale = minScale + rnd.NextSingle() * (maxScale - minScale);

            Actor asteroid = ShipManager.SpawnAsteroid(
                new Vector3(x, y, zDepth),
                (int)(scale * 200),
                texturePath
            );

            asteroid.Transform.Position = new Vector3(x, y, zDepth);
            asteroid.Transform.Rotation = new Vector3(0, 0, rnd.NextSingle() * 360f);
            asteroid.Transform.Scale = new Vector3(scale, scale, scale);

            if (rnd.NextSingle() < 0.7f)
            {
                Spin spin = new();
                asteroid.AddComponent(spin);
                spin.SpinSpeed = (rnd.NextSingle() * 2f - 1f) * 25f;
            }

            world.AddActor(asteroid);
        }
    }
}
