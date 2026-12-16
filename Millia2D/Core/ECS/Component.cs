using Millia2D.Attributes;
using Millia2D.Mathematics;

namespace Millia2D;

/// <summary>
/// Component class - attached to an object, it provides functionality and logic.
/// </summary>
public class Component
{
    /// <summary>
    /// Unique ID.
    /// </summary>
    public Guid GUID { get; private set; }

    public Actor? Actor { get; internal set; }

    public Transform Transform => Actor != null ? Actor.Transform : null;

    public bool hasStarted = false;

    public Component()
    {
        GUID = Guid.NewGuid();
    }

    internal void CheckRequiredAttributes()
    {
        Attribute[] attrs = Attribute.GetCustomAttributes(GetType());

        foreach (Attribute attr in attrs)
        {
            Log.Info("Working through attribute");
            if (attr is RequireComponentAttribute req)
            {
                Type wantedType = req.Component;
                if (Actor.GetComponent(wantedType) == null)
                {
                    throw new Exception(
                        $"{GetType().Name} requires a {wantedType.Name} on the same actor."
                    );
                }
            }
        }
    }

    public virtual void Preload() { }

    public virtual void Load() { }

    public virtual void PhysicsUpdate(double deltaTime) { }

    public virtual void Update(double deltaTime) { }

    public virtual void LateUpdate(double deltaTime) { }

    public virtual void OnDestroy() { }
}
