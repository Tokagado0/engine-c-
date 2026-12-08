using Android.Graphics;
using AndroidEngine.Components;
using AndroidEngine.Core;

namespace AndroidEngine.Scenes;

public class Scene
{
    public readonly List<GameObject> Objects = new();
    public RectF Bounds = new RectF(0, 0, 0, 0);
    public GameObject Selected;

    readonly List<Action> _restore = new();

    public GameObject Add(GameObject o) { o.Scene = this; Objects.Add(o); return o; }
    public void Remove(GameObject o) { Objects.Remove(o); if (Selected == o) Selected = null; }

    public void Update(float dt) { foreach (var o in Objects.ToArray()) o.Update(dt); }
    public void Draw(Canvas canvas) { foreach (var o in Objects.ToArray()) o.Draw(canvas); }

    public GameObject HitTest(float x, float y)
    {
        for (int i = Objects.Count - 1; i >= 0; i--)
        {
            var o = Objects[i];
            float r = (o.GetComponent<ShapeRenderer>()?.Size ?? 50) / 2f;
            if (Math.Abs(x - o.Transform.Position.X) <= r && Math.Abs(y - o.Transform.Position.Y) <= r) return o;
        }
        return null;
    }

    /// <summary>Guarda posição/velocidade (2D e 3D) para voltar ao pressionar Parar.</summary>
    public void SaveState()
    {
        _restore.Clear();
        foreach (var o in Objects)
        {
            var t = o.Transform; var p = t.Position;
            _restore.Add(() => t.Position = p);
            var rb = o.GetComponent<RigidBody2D>();
            if (rb != null) { var v = rb.Velocity; _restore.Add(() => rb.Velocity = v); }
            var t3 = o.GetComponent<Transform3D>();
            if (t3 != null) { var pp = t3.Position; var rr = t3.Rotation; _restore.Add(() => { t3.Position = pp; t3.Rotation = rr; }); }
            var rb3 = o.GetComponent<RigidBody3D>();
            if (rb3 != null) { var v3 = rb3.Velocity; _restore.Add(() => rb3.Velocity = v3); }
        }
    }

    public void RestoreState() { foreach (var a in _restore) a(); }
}
