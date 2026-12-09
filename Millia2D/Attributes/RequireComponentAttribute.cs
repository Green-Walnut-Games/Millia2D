namespace Millia2D.Attributes;

public class RequireComponentAttribute : System.Attribute
{
    internal Type Component;

    public RequireComponentAttribute(Type ComponentType)
    {
        Component = ComponentType;
    }
}
