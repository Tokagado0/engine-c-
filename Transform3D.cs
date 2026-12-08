using AndroidEngine.Core;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

public class Transform3D : Component
{
    public Vec3 Position;
    public Vec3 Rotation;                 // graus (X, Y, Z)
    public Vec3 Scale = Vec3.One;
}
