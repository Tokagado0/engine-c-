using Android.Graphics;
using AndroidEngine.Scenes;

namespace AndroidEngine.Components;

public enum ShapeType { Circle, Square }

public class ShapeRenderer : Component
{
    public ShapeType Shape = ShapeType.Circle;
    public float Size = 80;
    public Color Color = Color.White;

    readonly Paint _fill = new Paint(PaintFlags.AntiAlias);
    readonly Paint _outline = new Paint(PaintFlags.AntiAlias)
        { Color = Color.White, StrokeWidth = 4 };

    public override void Draw(Canvas canvas)
    {
        _fill.Color = Color;
        _outline.SetStyle(Paint.Style.Stroke);
        var p = Owner.Transform.Position;
        float h = Size / 2f;
        bool selected = Owner.Scene?.Selected == Owner;

        if (Shape == ShapeType.Circle)
        {
            canvas.DrawCircle(p.X, p.Y, h, _fill);
            if (selected) canvas.DrawCircle(p.X, p.Y, h + 4, _outline);
        }
        else
        {
            canvas.DrawRect(p.X - h, p.Y - h, p.X + h, p.Y + h, _fill);
            if (selected) canvas.DrawRect(p.X - h - 4, p.Y - h - 4, p.X + h + 4, p.Y + h + 4, _outline);
        }
    }
}
