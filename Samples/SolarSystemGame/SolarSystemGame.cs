using System.Drawing;
using Millia2D;
using Millia2D.Animation;
using Millia2D.Inputs;
using Millia2D.Rendering;
using Millia2D.UI;

namespace SolarSystemGame;

public class SolarSystemGame : MilliaGame
{
    Scene world = new("Solar System");

    List<(Resource, int)> StartingResources = [(Resource.CREDITS, 10000)];

    public override void Init()
    {
        base.Init();

        Window.SetFullscreen();
        Window.SetRendererHeight(50);
        Input.DefineAxis("Vertical", Keys.W, Keys.S);
        Input.DefineAxis("Horizontal", Keys.D, Keys.A);

        Window.SetBackgroundColor(Color.Black);

        SetupWorld();

        foreach (var pair in StartingResources)
        {
            ResourceManager.AddResource(pair.Item1, pair.Item2);
        }
    }

    private void SetupWorld()
    {
        SpawnEarth();
        SpawnSun();

        Actor playerControls = new();

        BuildingPlacement placement = new(world);
        playerControls.AddComponent(placement);

        Actor selectedLabelActor = new();
        Label selectedBuildingLabel = new();
        placement.currentIndexLabel = selectedBuildingLabel;
        selectedLabelActor.AddComponent(selectedBuildingLabel);
        selectedBuildingLabel.PositionOffset.Y = 25;

        CameraController camera = new();
        playerControls.AddComponent(camera);

        ResourcesUI ui = new();
        playerControls.AddComponent(ui);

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

        world.AddActor(playerControls);
        world.AddActor(selectedLabelActor);
        world.AddActor(shipsActor);
        world.AddActor(timeScale);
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
}
