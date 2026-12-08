using Android.Graphics;

namespace AndroidEngine.Scenes;

/// <summary>Base de todo comportamento. Herde daqui para criar novos componentes.</summary>
public abstract class Component
{
    public GameObject Owner { get; internal set; }
    public virtual void Start() { }
    public virtual void Update(float dt) { }
    public virtual void Draw(Canvas canvas) { }
}
