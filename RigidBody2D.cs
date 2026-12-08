using AndroidEngine.Core;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

/// <summary>Física simples: gravidade + quique nas bordas da tela.</summary>
public class RigidBody2D : Component
{
    public Vec2 Velocity;
    public float Gravity = 900f;
    public float Bounce = 0.7f;

    public override void Update(float dt)
    {
        var b = Owner.Scene.Bounds;
        if (b.Width() <= 0) return;

        Velocity.Y += Gravity * dt;
        var t = Owner.Transform;
        t.Position += Velocity * dt;

        float h = (Owner.GetComponent<ShapeRenderer>()?.Size ?? 50) / 2f;
        if (t.Position.Y + h > b.Bottom) { t.Position.Y = b.Bottom - h; Velocity.Y = -Velocity.Y * Bounce; }
        if (t.Position.Y - h < b.Top)    { t.Position.Y = b.Top + h;    Velocity.Y = -Velocity.Y * Bounce; }
        if (t.Position.X + h > b.Right)  { t.Position.X = b.Right - h;  Velocity.X = -Velocity.X * Bounce; }
        if (t.Position.X - h < b.Left)   { t.Position.X = b.Left + h;   Velocity.X = -Velocity.X * Bounce; }
    }
}
