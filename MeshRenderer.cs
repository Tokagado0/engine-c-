using Android.Graphics;
using AndroidEngine.Graphics3D;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

public class MeshRenderer : Component
{
    public MeshType Mesh = MeshType.Cube;
    public Color Color = Color.White;
}
