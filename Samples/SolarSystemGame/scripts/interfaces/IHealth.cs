namespace SolarSystemGame;

public interface IHealth
{
    public int Health { get; }
    public int MaxHealth { get; }
    public void TakeDamage(int damage);
    public void RegenHealth(int regen);
    public void Die();
}
