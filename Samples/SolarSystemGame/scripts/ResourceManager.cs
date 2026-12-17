namespace SolarSystemGame;

public static class Resources
{
    public static ResourceManager Player { get; } = new();
    public static ResourceManager Enemy { get; } = new();
}

public class ResourceManager
{
    public Dictionary<Resource, int> Resources { get; private set; } = new();

    public int GetResource(Resource res)
    {
        if (!Resources.ContainsKey(res))
        {
            Resources.Add(res, 0);
        }

        return Resources[res];
    }

    public void AddResource(Resource res, int num)
    {
        if (!Resources.ContainsKey(res))
        {
            Resources.Add(res, num);
        }
        else
        {
            Resources[res] = GetResource(res) + num;
        }
    }
}
