namespace SolarSystemGame;

public static class ResourceManager
{
    public static Dictionary<Resource, int> Resources { get; private set; } = new();

    public static int GetResource(Resource res)
    {
        if (!Resources.ContainsKey(res))
        {
            Resources.Add(res, 0);
        }

        return Resources[res];
    }

    public static void AddResource(Resource res, int num)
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
