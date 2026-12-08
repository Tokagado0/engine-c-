using System.Diagnostics;
using Android.Opengl;
using Javax.Microedition.Khronos.Opengles;
using AndroidEngine.Components;
using AndroidEngine.Core;

namespace AndroidEngine.Graphics3D;

/// <summary>Renderizador OpenGL ES 2.0: câmera, matrizes e luz direcional simples.</summary>
public class Renderer3D : Java.Lang.Object, GLSurfaceView.IRenderer
{
    const string Vert = @"
uniform mat4 uMVP; uniform mat4 uModel;
attribute vec3 aPos; attribute vec3 aNormal;
varying vec3 vNormal;
void main(){ vNormal = vec3(uModel * vec4(aNormal, 0.0)); gl_Position = uMVP * vec4(aPos, 1.0); }";

    const string Frag = @"
precision mediump float;
uniform vec3 uColor; uniform vec3 uLightDir; uniform float uSel;
varying vec3 vNormal;
void main(){
  float d = max(dot(normalize(vNormal), normalize(uLightDir)), 0.0);
  vec3 c = uColor * (0.25 + 0.75 * d);
  c = mix(c, vec3(1.0), uSel * 0.35);
  gl_FragColor = vec4(c, 1.0);
}";

    readonly GameEngine _engine;
    readonly Dictionary<MeshType, Mesh> _meshes = new();
    readonly Stopwatch _sw = Stopwatch.StartNew();
    long _last;
    int _prog, _aPos, _aNormal, _uMvp, _uModel, _uColor, _uLight, _uSel;
    float _aspect = 1f;

    public Renderer3D(GameEngine engine) { _engine = engine; }

    static int Compile(int type, string src)
    {
        int s = GLES20.GlCreateShader(type);
        GLES20.GlShaderSource(s, src);
        GLES20.GlCompileShader(s);
        var status = new int[1];
        GLES20.GlGetShaderiv(s, GLES20.GlCompileStatus, status, 0);
        if (status[0] == 0)
            Android.Util.Log.Error("AndroidEngine", "Shader falhou: " + GLES20.GlGetShaderInfoLog(s));
        return s;
    }

    public void OnSurfaceCreated(IGL10 gl, Javax.Microedition.Khronos.Egl.EGLConfig config)
    {
        _prog = GLES20.GlCreateProgram();
        GLES20.GlAttachShader(_prog, Compile(GLES20.GlVertexShader, Vert));
        GLES20.GlAttachShader(_prog, Compile(GLES20.GlFragmentShader, Frag));
        GLES20.GlLinkProgram(_prog);
        _aPos = GLES20.GlGetAttribLocation(_prog, "aPos");
        _aNormal = GLES20.GlGetAttribLocation(_prog, "aNormal");
        _uMvp = GLES20.GlGetUniformLocation(_prog, "uMVP");
        _uModel = GLES20.GlGetUniformLocation(_prog, "uModel");
        _uColor = GLES20.GlGetUniformLocation(_prog, "uColor");
        _uLight = GLES20.GlGetUniformLocation(_prog, "uLightDir");
        _uSel = GLES20.GlGetUniformLocation(_prog, "uSel");
        _meshes.Clear();
        GLES20.GlEnable(GLES20.GlDepthTest);
        _last = _sw.ElapsedMilliseconds;
    }

    public void OnSurfaceChanged(IGL10 gl, int width, int height)
    {
        GLES20.GlViewport(0, 0, width, height);
        _aspect = height == 0 ? 1f : (float)width / height;
    }

    public void OnDrawFrame(IGL10 gl)
    {
        long now = _sw.ElapsedMilliseconds;
        float dt = Math.Min((now - _last) / 1000f, 0.05f);
        _last = now;
        _engine.Update(dt);

        GLES20.GlClearColor(0.06f, 0.09f, 0.13f, 1f);
        GLES20.GlClear(GLES20.GlColorBufferBit | GLES20.GlDepthBufferBit);
        GLES20.GlUseProgram(_prog);

        var proj = new float[16]; var view = new float[16]; var vp = new float[16];
        var model = new float[16]; var mvp = new float[16];
        Android.Opengl.Matrix.PerspectiveM(proj, 0, 60f, _aspect, 0.1f, 100f);
        var e = _engine.Camera.Eye(); var t0 = _engine.Camera.Target;
        Android.Opengl.Matrix.SetLookAtM(view, 0, e.X, e.Y, e.Z, t0.X, t0.Y, t0.Z, 0f, 1f, 0f);
        Android.Opengl.Matrix.MultiplyMM(vp, 0, proj, 0, view, 0);
        GLES20.GlUniform3f(_uLight, 0.5f, 1f, 0.3f);

        lock (_engine.SyncRoot)
        {
            foreach (var o in _engine.Scene3D.Objects)
            {
                var mr = o.GetComponent<MeshRenderer>();
                var t = o.GetComponent<Transform3D>();
                if (mr == null || t == null) continue;
                if (!_meshes.TryGetValue(mr.Mesh, out var mesh)) _meshes[mr.Mesh] = mesh = Mesh.Create(mr.Mesh);

                Android.Opengl.Matrix.SetIdentityM(model, 0);
                Android.Opengl.Matrix.TranslateM(model, 0, t.Position.X, t.Position.Y, t.Position.Z);
                Android.Opengl.Matrix.RotateM(model, 0, t.Rotation.Y, 0f, 1f, 0f);
                Android.Opengl.Matrix.RotateM(model, 0, t.Rotation.X, 1f, 0f, 0f);
                Android.Opengl.Matrix.RotateM(model, 0, t.Rotation.Z, 0f, 0f, 1f);
                Android.Opengl.Matrix.ScaleM(model, 0, t.Scale.X, t.Scale.Y, t.Scale.Z);
                Android.Opengl.Matrix.MultiplyMM(mvp, 0, vp, 0, model, 0);

                GLES20.GlUniformMatrix4fv(_uMvp, 1, false, mvp, 0);
                GLES20.GlUniformMatrix4fv(_uModel, 1, false, model, 0);
                GLES20.GlUniform3f(_uColor, mr.Color.R / 255f, mr.Color.G / 255f, mr.Color.B / 255f);
                GLES20.GlUniform1f(_uSel, _engine.Scene3D.Selected == o ? 1f : 0f);
                mesh.Draw(_aPos, _aNormal);
            }
        }
    }
}
