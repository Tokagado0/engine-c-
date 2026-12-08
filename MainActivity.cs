using Android.App;
using Android.OS;
using AndroidEngine.Core;
using AndroidEngine.UI;

namespace AndroidEngine;

[Activity(Label = "Android Engine", MainLauncher = true, Exported = true,
          Theme = "@android:style/Theme.DeviceDefault.NoActionBar")]
public class MainActivity : Activity
{
    readonly GameEngine _engine = new GameEngine();
    EditorUi _ui;

    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        _ui = new EditorUi(this, _engine);
        SetContentView(_ui.Build());
    }

    protected override void OnResume() { base.OnResume(); _ui?.OnResume(); }

    protected override void OnPause()
    {
        if (_engine.IsPlaying) _engine.Stop();
        _ui?.OnPause();
        base.OnPause();
    }
}
