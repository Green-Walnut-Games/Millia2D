namespace Millia2D.StateMachineBehaviour;

public abstract class StateMachine : Component
{
    // Each machine may have many states
    // How do we define a state transition?
    // Machine will have a starting state
    public State StartingState { get; set; }
    public State State { get; private set; }

    public override void Load()
    {
        base.Load();

        if (StartingState == null)
        {
            throw new Exception($"Starting state not set on State Machine {GUID}");
        }

        State = StartingState;
        State.Machine = this;
    }
}
