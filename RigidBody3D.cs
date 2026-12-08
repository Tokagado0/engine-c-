using AndroidEngine.Core;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

/// <summary>Física 3D simples: gravidade e quique no chão (y = 0).</summary>
public class RigidBody3D : Component
{
    public Vec3 Velocity;
    public float Gravity = 9.8f;
    public float Bounce = 0.5f;

    public override void Update(float dt)
    {
        var t = Owner.GetComponent<Transform3D>();
        if (t == null) return;
        Velocity.Y -= Gravity * dt;
        t.Position += Velocity * dt;
        float h = t.Scale.Y * 0.5f;
        if (t.Position.Y - h < 0f)
        {
            t.Position.Y = h;
            Velocity.Y = -Velocity.Y * Bounce;
            if (MathF.Abs(Velocity.Y) < 0.3f) Velocity.Y = 0f;
        }
    }
}
