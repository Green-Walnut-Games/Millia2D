namespace Millia2D.StateMachineBehaviour;

public abstract class State
{
    public StateMachine Machine { get; internal set; }
    public string StateName { get; set; }

    public virtual void Update(double deltaTime) { }

    public virtual void PhysicsUpdate(double deltaTime) { }
}
