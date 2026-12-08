using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Views;
using System.Diagnostics;
using AndroidEngine.Scenes;

namespace AndroidEngine.Core;

/// <summary>SurfaceView que roda o game loop (~60 FPS) em thread própria e trata toque.</summary>
public class GameView : SurfaceView, ISurfaceHolderCallback
{
    public GameEngine Engine { get; }
    public event Action<GameObject> SelectionChanged;

    Thread _thread;
    volatile bool _running;
    bool _dragging;

    public GameView(Context context, GameEngine engine) : base(context)
    {
        Engine = engine;
        Holder.AddCallback(this);
    }

    public void SurfaceCreated(ISurfaceHolder holder)
    {
        _running = true;
        _thread = new Thread(Loop) { IsBackground = true };
        _thread.Start();
    }

    public void SurfaceChanged(ISurfaceHolder holder, [GeneratedEnum] Format format, int width, int height)
    {
        lock (Engine.SyncRoot) { Engine.Scene.Bounds = new RectF(0, 0, width, height); }
    }

    public void SurfaceDestroyed(ISurfaceHolder holder)
    {
        _running = false;
        _thread?.Join();
    }

    void Loop()
    {
        var sw = Stopwatch.StartNew();
        long last = sw.ElapsedMilliseconds;
        while (_running)
        {
            long now = sw.ElapsedMilliseconds;
            float dt = Math.Min((now - last) / 1000f, 0.05f);
            last = now;

            Engine.Update(dt);
            var canvas = Holder.LockCanvas();
            if (canvas != null)
            {
                try { Engine.Draw(canvas); }
                finally { Holder.UnlockCanvasAndPost(canvas); }
            }
            long spent = sw.ElapsedMilliseconds - now;
            if (spent < 16) Thread.Sleep((int)(16 - spent));
        }
    }

    public override bool OnTouchEvent(MotionEvent e)
    {
        switch (e.Action)
        {
            case MotionEventActions.Down:
                GameObject picked;
                lock (Engine.SyncRoot)
                {
                    picked = Engine.Scene.HitTest(e.GetX(), e.GetY());
                    Engine.Scene.Selected = picked;
                }
                _dragging = picked != null;
                SelectionChanged?.Invoke(picked);
                return true;
            case MotionEventActions.Move:
                if (_dragging)
                {
                    lock (Engine.SyncRoot)
                    {
                        var sel = Engine.Scene.Selected;
                        if (sel != null)
                        {
                            sel.Transform.Position = new Vec2(e.GetX(), e.GetY());
                            var rb = sel.GetComponent<Components.RigidBody2D>();
                            if (rb != null) rb.Velocity = Vec2.Zero;
                        }
                    }
                }
                return true;
            case MotionEventActions.Up:
            case MotionEventActions.Cancel:
                _dragging = false;
                return true;
        }
        return base.OnTouchEvent(e);
    }
}
