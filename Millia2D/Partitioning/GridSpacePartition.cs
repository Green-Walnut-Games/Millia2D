using Millia2D.Mathematics;

namespace Millia2D.Partitioning;

public class GridSpacePartition
{
    // Reference to Transforms within each cell
    // Way to query from a point to other cells nearby

    // Can we rebuild and repartition the grid every time we do a larger than previous query?

    // Figure out the bounds of the grid - where should it start, where should it end.
}

public class PartitionCell
{
    public List<Transform> Transforms { get; private set; } = new();

    public void AddTransform(Transform tr)
    {
        Transforms.Add(tr);
    }

    public void RemoveTransform(Transform tr)
    {
        Transforms.Remove(tr);
    }
}
