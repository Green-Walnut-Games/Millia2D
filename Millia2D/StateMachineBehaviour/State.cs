namespace Millia2D.StateMachineBehaviour;

public interface IState<TState>
    where TState : IState<TState>
{
    public TState EndState { get; set; }
    public string StateName { get; set; }
}
