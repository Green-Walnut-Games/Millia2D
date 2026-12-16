namespace Millia2D.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class RequireComponentAttribute : Attribute
{
    internal Type Component;

    public RequireComponentAttribute(Type ComponentType)
    {
        Component = ComponentType;
    }
}
