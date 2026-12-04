using Millia2D.Rendering;
using Millia2D.StateMachineBehaviour;

namespace Millia2D.Animation;

public class Animation : State
{
    public new Animator Machine;

    // Only support fixed timescale animation for now
    // i.e. you cannot have a varied amount of time between frames
    public List<Texture> Textures { get; set; } = new();
    public float Length { get; set; } = 1;
    public bool Loop { get; set; } = false;

    public Animation EndState { get; set; }

    private double currentTime = 0;
    private int currentFrame = -1;

    public Animation(List<Texture> textures, Animation? endState = null)
    {
        Textures = textures;
        EndState = endState;
    }

    public override void Update(double deltaTime)
    {
        currentTime += deltaTime;

        if (currentTime >= Length)
        {
            if (Loop)
            {
                // Loop, so reset
                currentTime %= Length;
            }
            else
            {
                // Do not loop, go to end anim
                Machine.Transition(EndState);
                currentTime = Length;
            }
        }

        int frame = (int)(currentTime / Length * Textures.Count);
        frame = Math.Clamp(frame, 0, Textures.Count - 1);

        if (frame != currentFrame)
        {
            currentFrame = frame;
            ChangeSprite(Textures[frame]);
        }
    }

    private void ChangeSprite(Texture texture)
    {
        if (Machine.TargetSprite == null)
        {
            Log.Warning("Machine target sprite is null");
        }

        Machine.TargetSprite.Texture = texture;
    }

    /// <summary>
    /// Resets animation back to start.
    /// </summary>
    public void Reset()
    {
        currentTime = 0;
    }
}
