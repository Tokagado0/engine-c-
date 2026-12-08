namespace AndroidEngine.Core;

/// <summary>Câmera orbital: gira em volta de Target. Arraste = girar, pinça = zoom.</summary>
public class Camera3D
{
    public float Yaw = 45, Pitch = 30, Distance = 9;
    public Vec3 Target = new Vec3(0, 0.5f, 0);

    public Vec3 Eye()
    {
        float y = Yaw * MathF.PI / 180f, p = Pitch * MathF.PI / 180f;
        return new Vec3(Target.X + Distance * MathF.Cos(p) * MathF.Cos(y),
                        Target.Y + Distance * MathF.Sin(p),
                        Target.Z + Distance * MathF.Cos(p) * MathF.Sin(y));
    }

    public void Orbit(float dx, float dy)
    {
        Yaw += dx * 0.4f;
        Pitch = Math.Clamp(Pitch + dy * 0.4f, 5f, 85f);
    }
}
