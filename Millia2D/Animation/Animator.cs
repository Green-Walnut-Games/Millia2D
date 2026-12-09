using Millia2D.Attributes;
using Millia2D.Rendering;
using Millia2D.StateMachineBehaviour;

namespace Millia2D.Animation;

[RequireComponent(typeof(Sprite))]
public class Animator : StateMachine<Animation>
{
    public Sprite TargetSprite { get; private set; }
    public Animation StartingState { get; set; }
    public Animation State { get; private set; }

    // Animation state should live on Animator
    private double currentTime = 0;
    private int currentFrame = -1;

    public Animator(Animation start, Sprite targetSprite)
    {
        StartingState = start;
        TargetSprite = targetSprite;

        Transition(StartingState);
    }

    public override void Load() { }

    public override void Update(double deltaTime)
    {
        currentTime += deltaTime;

        if (currentTime >= State.Length)
        {
            if (State.Loop)
            {
                // Loop, so reset
                currentTime %= State.Length;
            }
            else
            {
                // Do not loop, go to end anim
                Transition(State.EndState);
                currentTime = State.Length;
            }
        }

        int frame = (int)(currentTime / State.Length * State.Textures.Count);
        frame = Math.Clamp(frame, 0, State.Textures.Count - 1);

        if (frame != currentFrame)
        {
            currentFrame = frame;
            TargetSprite.Texture = State.Textures[frame];
        }
    }

    /// <summary>
    /// Resets animation back to start.
    /// </summary>
    public void Reset()
    {
        currentTime = 0;
    }

    public void Transition(Animation targetState)
    {
        State = targetState;
        Reset();
    }
}
