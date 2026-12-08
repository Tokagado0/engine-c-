using Android.App;
using Android.Graphics;
using Android.Views;
using Android.Widget;
using AndroidEngine.Components;
using AndroidEngine.Core;
using AndroidEngine.Graphics3D;
using AndroidEngine.Scenes;

namespace AndroidEngine.UI;

/// <summary>Editor em código (sem XML): barra de ferramentas, viewport 2D/3D e inspetor.</summary>
public class EditorUi
{
    readonly Activity _act;
    readonly GameEngine _engine;
    GameView _view2d;
    GameView3D _view3d;
    Button _play, _mode;
    TextView _title, _sizeLbl, _gravLbl;
    SeekBar _size, _gravity;
    readonly List<View> _only2d = new(), _only3d = new();
    bool _updating, _is3d;

    static readonly string[] Palette = { "#EF5350", "#FFA726", "#FFEE58", "#66BB6A", "#42A5F5", "#AB47BC" };

    public EditorUi(Activity act, GameEngine engine) { _act = act; _engine = engine; }

    public void OnPause() { _view3d?.OnPause(); }
    public void OnResume() { _view3d?.OnResume(); }

    int Dp(int v) => (int)(v * _act.Resources.DisplayMetrics.Density);

    GameObject Selected { get { lock (_engine.SyncRoot) { return (_is3d ? _engine.Scene3D : _engine.Scene).Selected; } } }

    public View Build()
    {
        var root = new LinearLayout(_act) { Orientation = Orientation.Vertical };
        root.SetBackgroundColor(Color.ParseColor("#0B1118"));

        // Barra de ferramentas (rola para o lado)
        var scroll = new HorizontalScrollView(_act);
        var bar = new LinearLayout(_act) { Orientation = Orientation.Horizontal };
        bar.SetPadding(Dp(6), Dp(4), Dp(6), Dp(4));
        scroll.AddView(bar);

        _play = Btn(bar, "▶ Play", () =>
        {
            if (_engine.IsPlaying) { _engine.Stop(); _play.Text = "▶ Play"; }
            else { _engine.Play(); _play.Text = "■ Parar"; }
        });
        _mode = Btn(bar, "Modo: 2D", ToggleMode);
        _only2d.Add(Btn(bar, "+ Círculo", () => { _engine.CreateObject(ShapeType.Circle); Refresh(); }));
        _only2d.Add(Btn(bar, "+ Quadrado", () => { _engine.CreateObject(ShapeType.Square); Refresh(); }));
        _only3d.Add(Btn(bar, "+ Cubo", () => { _engine.CreateObject3D(MeshType.Cube); Refresh(); }));
        _only3d.Add(Btn(bar, "+ Esfera", () => { _engine.CreateObject3D(MeshType.Sphere); Refresh(); }));
        _only3d.Add(Btn(bar, "Próximo", NextObject));
        Btn(bar, "Excluir", DeleteSelected);
        root.AddView(scroll);

        // Viewports (só um fica visível)
        var frame = new FrameLayout(_act);
        _view2d = new GameView(_act, _engine);
        _view2d.SelectionChanged += _ => _act.RunOnUiThread(Refresh);
        _view3d = new GameView3D(_act, _engine) { Visibility = ViewStates.Gone };
        frame.AddView(_view2d, new FrameLayout.LayoutParams(-1, -1));
        frame.AddView(_view3d, new FrameLayout.LayoutParams(-1, -1));
        root.AddView(frame, new LinearLayout.LayoutParams(-1, 0, 1f));

        // Inspetor
        var insp = new LinearLayout(_act) { Orientation = Orientation.Vertical };
        insp.SetPadding(Dp(12), Dp(8), Dp(12), Dp(8));
        insp.SetBackgroundColor(Color.ParseColor("#16212C"));
        _title = Label("Nenhum objeto selecionado", 16, true);
        insp.AddView(_title);

        _sizeLbl = Label("Tamanho", 13, false);
        insp.AddView(_sizeLbl);
        _size = new SeekBar(_act) { Max = 190 };
        _size.ProgressChanged += (s, e) =>
        {
            if (_updating || !e.FromUser) return;
            if (_is3d) { float v = 0.2f + e.Progress * 0.1f; Edit<Transform3D>(t => t.Scale = new Vec3(v, v, v)); }
            else Edit<ShapeRenderer>(sr => sr.Size = e.Progress + 10);
        };
        insp.AddView(_size);

        _gravLbl = Label("Gravidade", 13, false);
        insp.AddView(_gravLbl);
        _gravity = new SeekBar(_act) { Max = 3000 };
        _gravity.ProgressChanged += (s, e) =>
        {
            if (_updating || !e.FromUser) return;
            if (_is3d) Edit<RigidBody3D>(rb => rb.Gravity = e.Progress / 100f);
            else Edit<RigidBody2D>(rb => rb.Gravity = e.Progress);
        };
        insp.AddView(_gravity);

        var colors = new LinearLayout(_act) { Orientation = Orientation.Horizontal };
        foreach (var hex in Palette)
        {
            var c = Color.ParseColor(hex);
            var b = new Button(_act);
            b.SetBackgroundColor(c);
            b.Click += (s, e) =>
            {
                if (_is3d) Edit<MeshRenderer>(m => m.Color = c);
                else Edit<ShapeRenderer>(sr => sr.Color = c);
            };
            var lp = new LinearLayout.LayoutParams(0, Dp(40), 1f);
            lp.SetMargins(Dp(3), Dp(6), Dp(3), 0);
            colors.AddView(b, lp);
        }
        insp.AddView(colors);
        root.AddView(insp);

        ApplyMode();
        return root;
    }

    void ToggleMode() { _is3d = !_is3d; ApplyMode(); }

    void ApplyMode()
    {
        _mode.Text = _is3d ? "Modo: 3D" : "Modo: 2D";
        _view2d.Visibility = _is3d ? ViewStates.Gone : ViewStates.Visible;
        _view3d.Visibility = _is3d ? ViewStates.Visible : ViewStates.Gone;
        foreach (var v in _only2d) v.Visibility = _is3d ? ViewStates.Gone : ViewStates.Visible;
        foreach (var v in _only3d) v.Visibility = _is3d ? ViewStates.Visible : ViewStates.Gone;
        _sizeLbl.Text = _is3d ? "Escala" : "Tamanho";
        _size.Max = _is3d ? 100 : 190;
        Refresh();
    }

    void NextObject()
    {
        lock (_engine.SyncRoot)
        {
            var s = _engine.Scene3D;
            if (s.Objects.Count > 0) s.Selected = s.Objects[(s.Objects.IndexOf(s.Selected) + 1) % s.Objects.Count];
        }
        Refresh();
    }

    void DeleteSelected()
    {
        lock (_engine.SyncRoot)
        {
            var scene = _is3d ? _engine.Scene3D : _engine.Scene;
            if (scene.Selected != null) scene.Remove(scene.Selected);
        }
        Refresh();
    }

    void Edit<T>(Action<T> change) where T : Component
    {
        lock (_engine.SyncRoot)
        {
            var c = (_is3d ? _engine.Scene3D : _engine.Scene).Selected?.GetComponent<T>();
            if (c != null) change(c);
        }
    }

    void Refresh()
    {
        var sel = Selected;
        _updating = true;
        if (sel == null) _title.Text = "Nenhum objeto selecionado";
        else
        {
            _title.Text = sel.Name;
            if (_is3d)
            {
                var t = sel.GetComponent<Transform3D>(); var rb = sel.GetComponent<RigidBody3D>();
                if (t != null) _size.Progress = (int)Math.Clamp((t.Scale.X - 0.2f) / 0.1f, 0, 100);
                if (rb != null) _gravity.Progress = (int)Math.Clamp(rb.Gravity * 100f, 0, 3000);
            }
            else
            {
                var sr = sel.GetComponent<ShapeRenderer>(); var rb = sel.GetComponent<RigidBody2D>();
                if (sr != null) _size.Progress = (int)Math.Clamp(sr.Size - 10, 0, 190);
                if (rb != null) _gravity.Progress = (int)Math.Clamp(rb.Gravity, 0, 3000);
            }
        }
        _updating = false;
    }

    Button Btn(LinearLayout parent, string text, Action onClick)
    {
        var b = new Button(_act) { Text = text };
        b.SetAllCaps(false);
        b.SetTextSize(Android.Util.ComplexUnitType.Sp, 13);
        b.Click += (s, e) => onClick();
        parent.AddView(b, new LinearLayout.LayoutParams(-2, -2));
        return b;
    }

    TextView Label(string text, int sp, bool bold)
    {
        var t = new TextView(_act) { Text = text };
        t.SetTextColor(Color.White);
        t.SetTextSize(Android.Util.ComplexUnitType.Sp, sp);
        if (bold) t.SetTypeface(null, TypefaceStyle.Bold);
        return t;
    }
}
