using System.Drawing;
using Millia2D;
using Millia2D.Mathematics;

namespace SolarSystemGame;

public class HealthComponent : Component, IHealth
{
    public int Health => _health;

    public int MaxHealth => _maxHealth;

    public Action<Transform> OnDie;

    int _health;
    int _maxHealth = 100;

    public HealthComponent(int maxHealth)
    {
        _maxHealth = maxHealth;
        _health = _maxHealth;
    }

    float radius = 0.2f;
    int segments = 30;

    public override void Load()
    {
        base.Load();
        ShipManager.Health.Add(this);
    }

    public override void Update(double deltaTime)
    {
        DrawHealthRings();
    }

    private void DrawHealthRings()
    {
        float healthRatio = Math.Clamp((float)Health / MaxHealth, 0f, 1f);
        if (healthRatio > 0.8f)
            return;

        Vector3 center = Actor.Transform.Position;

        Color color = Color.FromArgb(
            255,
            (int)(255 * (1 - healthRatio)),
            (int)(255 * healthRatio),
            0
        );

        int segmentsToDraw = (int)MathF.Ceiling(healthRatio * segments);

        for (int i = 0; i < segmentsToDraw; i++)
        {
            float t0 = i / (float)segments;
            float t1 = MathF.Min((i + 1) / (float)segments, healthRatio);

            MilliaGame.Instance.DrawLine(PointOnRing(center, t0), PointOnRing(center, t1), color);
        }
    }

    private Vector3 PointOnRing(Vector3 center, float t)
    {
        float angle = MathF.PI / 2 - t * MathF.Tau;
        return new Vector3(
            center.X + MathF.Cos(angle) * radius,
            center.Y + MathF.Sin(angle) * radius,
            center.Z
        );
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;

        if (Health <= 0)
        {
            Die();
        }
    }

    public void RegenHealth(int regen)
    {
        _health += regen;
    }

    public void Die()
    {
        OnDie?.Invoke(Transform);
        Actor.Destroy();
    }
}
