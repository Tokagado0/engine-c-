using Android.Content;
using Android.Opengl;
using Android.Views;
using AndroidEngine.Core;
using AndroidEngine.Graphics3D;

namespace AndroidEngine.Core;

/// <summary>Viewport 3D. Um dedo gira a câmera, pinça dá zoom.</summary>
public class GameView3D : GLSurfaceView
{
    readonly GameEngine _engine;
    readonly ScaleGestureDetector _scale;
    float _lx, _ly;

    public GameView3D(Context context, GameEngine engine) : base(context)
    {
        _engine = engine;
        SetEGLContextClientVersion(2);
        SetRenderer(new Renderer3D(engine));
        RenderMode = Rendermode.Continuously;
        _scale = new ScaleGestureDetector(context, new ScaleListener(engine.Camera));
    }

    public override bool OnTouchEvent(MotionEvent e)
    {
        _scale.OnTouchEvent(e);
        if (e.Action == MotionEventActions.Move && e.PointerCount == 1 && !_scale.IsInProgress)
            _engine.Camera.Orbit(e.GetX() - _lx, e.GetY() - _ly);
        _lx = e.GetX(); _ly = e.GetY();
        return true;
    }

    class ScaleListener : ScaleGestureDetector.SimpleOnScaleGestureListener
    {
        readonly Camera3D _cam;
        public ScaleListener(Camera3D cam) { _cam = cam; }
        public override bool OnScale(ScaleGestureDetector detector)
        {
            _cam.Distance = Math.Clamp(_cam.Distance / detector.ScaleFactor, 2f, 40f);
            return true;
        }
    }
}
