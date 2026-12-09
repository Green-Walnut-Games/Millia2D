using Millia2D.Rendering;
using Millia2D.StateMachineBehaviour;

namespace Millia2D.Animation;

public class Animation : IState<Animation>
{
    // Only support fixed timescale animation for now
    // i.e. you cannot have a varied amount of time between frames
    public List<Texture> Textures { get; set; } = new();
    public float Length { get; set; } = 1;
    public bool Loop { get; set; } = false;

    public Animation EndState { get; set; }
    public string StateName { get; set; }

    public Animation(List<Texture> textures, Animation? endState = null)
    {
        Textures = textures;
        EndState = endState;
    }
}
