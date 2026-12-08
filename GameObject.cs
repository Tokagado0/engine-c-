using Android.Graphics;
using AndroidEngine.Components;

namespace AndroidEngine.Scenes;

public class GameObject
{
    readonly List<Component> _components = new();
    public string Name { get; set; }
    public Scene Scene { get; internal set; }
    public Transform Transform { get; }

    public GameObject(string name)
    {
        Name = name;
        Transform = AddComponent<Transform>();
    }

    public T AddComponent<T>() where T : Component, new()
    {
        var c = new T { Owner = this };
        _components.Add(c);
        c.Start();
        return c;
    }

    public T GetComponent<T>() where T : Component => _components.OfType<T>().FirstOrDefault();

    internal void Update(float dt) { foreach (var c in _components.ToArray()) c.Update(dt); }
    internal void Draw(Canvas canvas) { foreach (var c in _components.ToArray()) c.Draw(canvas); }
}
