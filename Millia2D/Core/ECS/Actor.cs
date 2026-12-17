using Millia2D.Mathematics;

namespace Millia2D;

/// <summary>
/// Actor class - represents an in-game object.
/// </summary>
public class Actor
{
    /// <summary>
    /// Unique ID.
    /// </summary>
    public Guid GUID { get; private set; }

    public bool Active { get; set; } = true;

    /// <summary>
    /// Human-readable actor name to be used in-game.
    /// </summary>
    public string ActorName { get; set; }

    /// <summary>
    /// Hashset of components attached to this actor.
    /// </summary>
    public HashSet<Component> Components { get; private set; } = new();

    /// <summary>
    /// Scene which holds the actor.
    /// </summary>
    public Scene Scene { get; internal set; }

    public Transform Transform { get; } = new();

    internal Action? BeforeDestroyAction;

    internal bool hasStarted = false;

    public Actor(string actorName = "New Actor")
    {
        GUID = Guid.NewGuid();
        ActorName = actorName;
        Transform.Actor = this;
    }

    /// <summary>
    /// Attach a component to this actor.
    /// </summary>
    /// <param name="component"></param>
    public void AddComponent(Component component)
    {
        Components.Add(component);
        component.Actor = this;

        if (hasStarted && !component.hasStarted)
        {
            component.Preload();
            component.CheckRequiredAttributes();
            component.Load();
            component.hasStarted = true;
        }
    }

    /// <summary>
    /// Detach a component from this actor.
    /// </summary>
    /// <param name="component"></param>
    public void RemoveComponent(Component component)
    {
        Components.Remove(component);
        component.Actor = null;
    }

    /// <summary>
    /// Return the first component of the type specified as the generic type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T GetComponent<T>()
        where T : Component
    {
        return Components.OfType<T>().FirstOrDefault();
    }

    public Component GetComponent(Type type)
    {
        return Components.FirstOrDefault(comp => type.IsAssignableFrom(comp.GetType()));
    }

    /// <summary>
    /// Return all components that match the type generic.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public IEnumerable<T> GetComponents<T>()
        where T : Component
    {
        return Components.OfType<T>();
    }

    internal bool pendingDestroy = false;

    public void Destroy()
    {
        // Queue destroy in scene
        if (pendingDestroy)
            return;
        pendingDestroy = true;
        Scene.QueueDestroy(this);
    }

    public void DestroyImmediate()
    {
        BeforeDestroyAction?.Invoke();

        // Iterate over copy
        foreach (var c in Components.ToList())
        {
            c.OnDestroy();
            RemoveComponent(c);
        }

        Scene.RemoveActor(this);
    }
}
