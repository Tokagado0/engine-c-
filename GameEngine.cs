using Android.Graphics;
using AndroidEngine.Components;
using AndroidEngine.Graphics3D;
using AndroidEngine.Scenes;

namespace AndroidEngine.Core;

/// <summary>Núcleo da engine: duas cenas (2D e 3D), câmera 3D e estado Play/Edit.</summary>
public class GameEngine
{
    public readonly object SyncRoot = new();
    public Scene Scene { get; } = new Scene();      // cena 2D
    public Scene Scene3D { get; } = new Scene();    // cena 3D
    public Camera3D Camera { get; } = new Camera3D();
    public bool IsPlaying { get; private set; }

    readonly Paint _grid = new Paint { Color = Color.ParseColor("#1E2A38"), StrokeWidth = 1 };
    readonly Random _rng = new Random();

    public GameEngine()
    {
        var ground = new GameObject("Chão");
        ground.AddComponent<Transform3D>().Scale = new Vec3(12, 1, 12);
        var mr = ground.AddComponent<MeshRenderer>();
        mr.Mesh = MeshType.Plane;
        mr.Color = Color.ParseColor("#3B5B4A");
        Scene3D.Add(ground);
    }

    public void Update(float dt)
    {
        lock (SyncRoot)
        {
            if (!IsPlaying) return;
            Scene.Update(dt);
            Scene3D.Update(dt);
        }
    }

    public void Draw(Canvas canvas)
    {
        lock (SyncRoot)
        {
            canvas.DrawColor(Color.ParseColor("#101820"));
            for (int x = 0; x < canvas.Width; x += 100) canvas.DrawLine(x, 0, x, canvas.Height, _grid);
            for (int y = 0; y < canvas.Height; y += 100) canvas.DrawLine(0, y, canvas.Width, y, _grid);
            Scene.Draw(canvas);
        }
    }

    public void Play() { lock (SyncRoot) { Scene.SaveState(); Scene3D.SaveState(); IsPlaying = true; } }
    public void Stop() { lock (SyncRoot) { IsPlaying = false; Scene.RestoreState(); Scene3D.RestoreState(); } }

    Color RandomColor() => Color.HSVToColor(new float[] { _rng.Next(360), 0.7f, 0.95f });

    public GameObject CreateObject(ShapeType shape)
    {
        lock (SyncRoot)
        {
            var go = new GameObject(shape == ShapeType.Circle ? "Círculo" : "Quadrado");
            go.Transform.Position = new Vec2(Scene.Bounds.CenterX(), Scene.Bounds.CenterY() / 2);
            var sr = go.AddComponent<ShapeRenderer>();
            sr.Shape = shape; sr.Color = RandomColor();
            go.AddComponent<RigidBody2D>();
            Scene.Add(go);
            Scene.Selected = go;
            return go;
        }
    }

    public GameObject CreateObject3D(MeshType mesh)
    {
        lock (SyncRoot)
        {
            var go = new GameObject(mesh == MeshType.Cube ? "Cubo" : "Esfera");
            var t = go.AddComponent<Transform3D>();
            t.Position = new Vec3((float)(_rng.NextDouble() * 2 - 1), 4f, (float)(_rng.NextDouble() * 2 - 1));
            var mr = go.AddComponent<MeshRenderer>();
            mr.Mesh = mesh; mr.Color = RandomColor();
            go.AddComponent<RigidBody3D>();
            if (mesh == MeshType.Cube) go.AddComponent<Rotator>();
            Scene3D.Add(go);
            Scene3D.Selected = go;
            return go;
        }
    }
}
