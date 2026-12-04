using Millia2D.Attributes;
using Millia2D.Rendering;
using Millia2D.StateMachineBehaviour;

namespace Millia2D.Animation;

[RequireComponent(typeof(Sprite))]
public class Animator : StateMachine
{
    public new Animation StartingState { get; private set; }
    public new Animation State { get; private set; }
    public Sprite TargetSprite { get; private set; }

    public Animator(Animation start, Sprite targetSprite)
    {
        StartingState = start;
        TargetSprite = targetSprite;

        Transition(StartingState);
        State.Machine = this;
    }

    public override void Load() { }

    public override void Update(double deltaTime)
    {
        base.Update(deltaTime);

        State.Update(deltaTime);
    }

    public void Transition(Animation targetState)
    {
        State = targetState;
        State.Reset();
        State.Machine = this;
    }
}
