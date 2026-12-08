using AndroidEngine.Core;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

/// <summary>Exemplo de componente: gira o objeto 3D. Use como modelo para seus scripts.</summary>
public class Rotator : Component
{
    public Vec3 Speed = new Vec3(0, 45, 0);   // graus por segundo

    public override void Update(float dt)
    {
        var t = Owner.GetComponent<Transform3D>();
        if (t != null) t.Rotation += Speed * dt;
    }
}
