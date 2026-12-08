using Android.Opengl;
using Java.Nio;

namespace AndroidEngine.Graphics3D;

public enum MeshType { Cube, Sphere, Plane }

/// <summary>Malha 3D (posição + normal intercalados). Crie novas formas em Mesh.Create.</summary>
public class Mesh
{
    readonly FloatBuffer _vb;
    readonly ShortBuffer _ib;
    readonly int _count;

    public Mesh(float[] verts, short[] idx)
    {
        _vb = ByteBuffer.AllocateDirect(verts.Length * 4).Order(ByteOrder.NativeOrder()).AsFloatBuffer();
        _vb.Put(verts); _vb.Position(0);
        _ib = ByteBuffer.AllocateDirect(idx.Length * 2).Order(ByteOrder.NativeOrder()).AsShortBuffer();
        _ib.Put(idx); _ib.Position(0);
        _count = idx.Length;
    }

    public void Draw(int aPos, int aNormal)
    {
        _vb.Position(0);
        GLES20.GlVertexAttribPointer(aPos, 3, GLES20.GlFloat, false, 24, _vb);
        GLES20.GlEnableVertexAttribArray(aPos);
        _vb.Position(3);
        GLES20.GlVertexAttribPointer(aNormal, 3, GLES20.GlFloat, false, 24, _vb);
        GLES20.GlEnableVertexAttribArray(aNormal);
        _ib.Position(0);
        GLES20.GlDrawElements(GLES20.GlTriangles, _count, GLES20.GlUnsignedShort, _ib);
    }

    public static Mesh Create(MeshType type) => type switch
    {
        MeshType.Cube => Cube(),
        MeshType.Sphere => Sphere(),
        _ => PlaneMesh(),
    };

    static Mesh Cube()
    {
        var v = new List<float>(); var idx = new List<short>();
        float[][] normals =
        {
            new[] { 1f, 0f, 0f }, new[] { -1f, 0f, 0f }, new[] { 0f, 1f, 0f },
            new[] { 0f, -1f, 0f }, new[] { 0f, 0f, 1f }, new[] { 0f, 0f, -1f },
        };
        foreach (var n in normals)
        {
            float[] u = MathF.Abs(n[1]) > 0.5f ? new[] { 1f, 0f, 0f } : new[] { 0f, 1f, 0f };
            float[] w = { n[1] * u[2] - n[2] * u[1], n[2] * u[0] - n[0] * u[2], n[0] * u[1] - n[1] * u[0] };
            short b = (short)(v.Count / 6);
            foreach (var (sx, sy) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
            {
                for (int k = 0; k < 3; k++) v.Add(n[k] * 0.5f + u[k] * 0.5f * sx + w[k] * 0.5f * sy);
                v.AddRange(n);
            }
            idx.AddRange(new short[] { b, (short)(b + 1), (short)(b + 2), b, (short)(b + 2), (short)(b + 3) });
        }
        return new Mesh(v.ToArray(), idx.ToArray());
    }

    static Mesh Sphere()
    {
        const int stacks = 16, slices = 24;
        var v = new List<float>(); var idx = new List<short>();
        for (int i = 0; i <= stacks; i++)
        {
            float th = MathF.PI * i / stacks;
            for (int j = 0; j <= slices; j++)
            {
                float ph = 2 * MathF.PI * j / slices;
                float x = MathF.Sin(th) * MathF.Cos(ph), y = MathF.Cos(th), z = MathF.Sin(th) * MathF.Sin(ph);
                v.AddRange(new[] { x * 0.5f, y * 0.5f, z * 0.5f, x, y, z });
            }
        }
        for (int i = 0; i < stacks; i++)
            for (int j = 0; j < slices; j++)
            {
                short a = (short)(i * (slices + 1) + j), b = (short)(a + slices + 1);
                idx.AddRange(new short[] { a, b, (short)(a + 1), (short)(a + 1), b, (short)(b + 1) });
            }
        return new Mesh(v.ToArray(), idx.ToArray());
    }

    static Mesh PlaneMesh()
    {
        float[] v =
        {
            -0.5f, 0, -0.5f, 0, 1, 0,   0.5f, 0, -0.5f, 0, 1, 0,
             0.5f, 0,  0.5f, 0, 1, 0,  -0.5f, 0,  0.5f, 0, 1, 0,
        };
        return new Mesh(v, new short[] { 0, 1, 2, 0, 2, 3 });
    }
}
