using Millia2D;
using Millia2D.UI;

namespace SolarSystemGame;

public class ResourcesUI : Component
{
    public Label resourcesLabel;

    public override void Update(double deltaTime)
    {
        string final = "";
        foreach (var res in Enum.GetValues(typeof(Resource)))
        {
            final += $"{res}: {Resources.Player.GetResource((Resource)res)} ";
        }
        resourcesLabel.Text = final;
    }
}

public class EnemyResourcesUI : Component
{
    public Label resourcesLabel;

    public override void Update(double deltaTime)
    {
        string final = "";
        foreach (var res in Enum.GetValues(typeof(Resource)))
        {
            final += $"{res}: {Resources.Enemy.GetResource((Resource)res)} ";
        }
        resourcesLabel.Text = final;
    }
}
