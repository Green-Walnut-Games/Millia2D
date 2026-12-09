namespace Millia2D.StateMachineBehaviour;

public abstract class StateMachine<TState> : Component
    where TState : IState<TState>
{
    public TState StartingState { get; set; }
    public TState State { get; set; }
}
