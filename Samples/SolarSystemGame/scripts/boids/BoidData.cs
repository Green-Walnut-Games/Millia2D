public struct BoidData
{
    public BoidData(
        float separationRange,
        float cohesionRange,
        float alignmentRange,
        float separationStrength,
        float cohesionStrength,
        float alignmentStrength,
        float toMouseStrength,
        float maxSpeed,
        float friction,
        float enemyVisionRange,
        float targetFollowStrength
    )
    {
        SeparationRange = separationRange;
        CohesionRange = cohesionRange;
        AlignmentRange = alignmentRange;
        SeparationStrength = separationStrength;
        CohesionStrength = cohesionStrength;
        AlignmentStrength = alignmentStrength;
        ToMouseStrength = toMouseStrength;
        MaxSpeed = maxSpeed;
        Friction = friction;
        EnemyVisionRange = enemyVisionRange;
        TargetFollowStrength = targetFollowStrength;
    }

    public float SeparationRange { get; set; } = 2f;
    public float CohesionRange { get; set; } = 5f;
    public float AlignmentRange { get; set; } = 6f;

    public float SeparationStrength { get; set; } = 100f;
    public float CohesionStrength { get; set; } = 7.5f;
    public float AlignmentStrength { get; set; } = 60f;
    public float ToMouseStrength { get; set; } = 10f;
    public float MaxSpeed { get; set; } = 0.1f;
    public float Friction { get; set; } = 0f;
    public float EnemyVisionRange { get; set; } = 10f;
    public float TargetFollowStrength { get; set; } = 150f;
}
