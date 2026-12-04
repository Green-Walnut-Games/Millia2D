using Millia2D;
using Millia2D.Animation;
using Millia2D.Rendering;

public class SolarSystemGame : MilliaGame
{
    public override void Init()
    {
        base.Init();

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

        world.AddActor(planet);
        AddScene(world);
    }
}
