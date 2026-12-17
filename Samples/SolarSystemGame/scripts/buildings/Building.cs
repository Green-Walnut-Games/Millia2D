using Millia2D;
using Millia2D.Attributes;
using Millia2D.Rendering;

namespace SolarSystemGame;

[
    RequireComponent(typeof(Sprite)),
    RequireComponent(typeof(FactionComponent)),
    RequireComponent(typeof(HealthComponent))
]
public class Building : Component
{
    public string Name { get; private set; }
    public string ImagePath { get; private set; }
    public List<(Resource, int)> BuildCost { get; private set; }
    public List<(Resource, int)> ResourceInputs { get; private set; }
    public List<(Resource, int)> ResourceOutputs { get; private set; }
    public HealthComponent Health { get; set; }

    public FactionComponent Faction { get; set; }

    public Building(Building copy)
    {
        Name = copy.Name;
        ImagePath = copy.ImagePath;
        BuildCost = new(copy.BuildCost);

        ResourceInputs = new(copy.ResourceInputs);
        ResourceOutputs = new(copy.ResourceOutputs);

        Health = new(copy.Health.MaxHealth);
        Faction = new(copy.Faction.Faction);
    }

    public Building(
        string name,
        string imagePath,
        int maxHealth,
        Faction faction,
        List<(Resource, int)> buildCost,
        List<(Resource, int)> inputs,
        List<(Resource, int)> outputs
    )
    {
        Name = name;
        ImagePath = imagePath;

        BuildCost = buildCost;
        ResourceInputs = inputs;
        ResourceOutputs = outputs;

        Health = new(maxHealth);
        Faction = new(faction);
    }

    public override void Preload()
    {
        Sprite sprite = Actor.GetComponent<Sprite>();
        sprite.Texture = new(ImagePath);

        Actor.AddComponent(Health);
        Actor.AddComponent(Faction);
    }
}
