using System.Drawing;
using Millia2D.Mathematics;
using SolarSystemGenerator;

namespace Millia2D.UI;

public class Label : Component
{
    public string Text { get; set; } = "New text";
    public double Size { get; set; } = 20;
    public Color Color { get; set; } = Color.White;
    public bool Underline { get; set; } = false;
    public string FontFace { get; set; } = "Arial";
    public UIAnchor Anchor { get; set; } = UIAnchor.TOPLEFT;

    // Background
    public bool Background { get; set; } = false;
    public Color BackgroundColor { get; set; } = Color.White;
    public int BackgroundPadding { get; set; } = 0;
    public Vector3 PositionOffset { get; set; } = Vector3.Zero();

    public int Width
    {
        get { return (int)MilliaGame.Instance.UIRenderer.MeasureLabel(this).X; }
        internal set;
    }
    public int Height
    {
        get { return (int)MilliaGame.Instance.UIRenderer.MeasureLabel(this).Y; }
        internal set;
    }
    public int BackgroundWidth { get; internal set; }
    public int BackgroundHeight { get; internal set; }

    public override void Preload()
    {
        base.Preload();

        MilliaGame.Instance.UIRenderer.AddText(this);
    }

    public override void OnDestroy()
    {
        MilliaGame.Instance.UIRenderer.RemoveText(this);
    }

    public bool IsPositionWithinRect(Vector3 position)
    {
        // TODO: Change this to use full rect sizings, for now use just background rect
        // so buttons have to have a background to be clickable

        int topLeftX = (int)Transform.Position.X - BackgroundPadding / 2;
        int topLeftY = (int)Transform.Position.Y - BackgroundPadding / 2;

        int botRightX = (int)Transform.Position.X + BackgroundWidth - BackgroundPadding / 2;
        int botRightY = (int)Transform.Position.Y + BackgroundHeight - BackgroundPadding / 2;

        if (position.X < topLeftX || position.X > botRightX)
        {
            return false;
        }

        if (position.Y < topLeftY || position.Y > botRightY)
        {
            return false;
        }

        return true;
    }

    public override void Update(double deltaTime)
    {
        // Based on anchor, set position accordingly
        Vector3 anchorPosition = Vector3.Zero();

        switch (Anchor)
        {
            case UIAnchor.TOPLEFT:
                anchorPosition = new Vector3(0, 0);
                break;
            case UIAnchor.TOPCENTER:
                anchorPosition = new Vector3(
                    MilliaGame.Instance.Window.WindowWidth / 2 - (Width / 2),
                    0
                );
                break;
            case UIAnchor.TOPRIGHT:
                anchorPosition = new Vector3(MilliaGame.Instance.Window.WindowWidth - Width, 0);
                break;
            case UIAnchor.LEFT:
                anchorPosition = new Vector3(
                    0,
                    MilliaGame.Instance.Window.WindowHeight / 2 - (Height / 2)
                );
                break;
            case UIAnchor.CENTER:
                anchorPosition = new Vector3(
                    MilliaGame.Instance.Window.WindowWidth / 2 - (Width / 2),
                    MilliaGame.Instance.Window.WindowHeight / 2 - (Height / 2)
                );
                break;
            case UIAnchor.RIGHT:
                anchorPosition = new Vector3(
                    MilliaGame.Instance.Window.WindowWidth - Width,
                    MilliaGame.Instance.Window.WindowHeight / 2 - (Height / 2)
                );
                break;
            case UIAnchor.BOTTOMLEFT:
                anchorPosition = new Vector3(0, MilliaGame.Instance.Window.WindowHeight - Height);
                break;
            case UIAnchor.BOTTOMCENTER:
                anchorPosition = new Vector3(
                    MilliaGame.Instance.Window.WindowWidth / 2 - (Width / 2),
                    MilliaGame.Instance.Window.WindowHeight - Height
                );
                break;
            case UIAnchor.BOTTOMRIGHT:
                anchorPosition = new Vector3(
                    MilliaGame.Instance.Window.WindowWidth - Width,
                    MilliaGame.Instance.Window.WindowHeight - Height
                );
                break;
        }

        Transform.Position = anchorPosition + PositionOffset;
    }

    // TODO: Add destroy for components to dispose of resources
}
