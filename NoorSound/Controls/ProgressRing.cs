// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

namespace NoorSound.Controls;

// A thin circle that fills up clockwise from the top. The mini player shows the audio progress with it.
// Progress goes from 0 to 1.
public class ProgressRing : GraphicsView, IDrawable
{
    private const float LineWidth = 3;

    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress), typeof(double), typeof(ProgressRing), 0.0, propertyChanged: Redraw);

    public static readonly BindableProperty RingColorProperty = BindableProperty.Create(
        nameof(RingColor), typeof(Color), typeof(ProgressRing), Colors.White, propertyChanged: Redraw);

    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(ProgressRing), Colors.Gray, propertyChanged: Redraw);

    // False shows only the plain circle
    public static readonly BindableProperty ShowProgressProperty = BindableProperty.Create(
        nameof(ShowProgress), typeof(bool), typeof(ProgressRing), true, propertyChanged: Redraw);

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    // The part that is done
    public Color RingColor
    {
        get => (Color)GetValue(RingColorProperty);
        set => SetValue(RingColorProperty, value);
    }

    // The full circle behind it
    public Color TrackColor
    {
        get => (Color)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public bool ShowProgress
    {
        get => (bool)GetValue(ShowProgressProperty);
        set => SetValue(ShowProgressProperty, value);
    }

    public ProgressRing()
    {
        Drawable = this;   // this class draws itself (see Draw below)
    }

    private static void Redraw(BindableObject bindable, object oldValue, object newValue)
        => ((ProgressRing)bindable).Invalidate();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // Half of the line falls outside the circle, so the circle is a bit smaller than the view
        var size = Math.Min(dirtyRect.Width, dirtyRect.Height) - LineWidth;
        var x = dirtyRect.Center.X - size / 2;
        var y = dirtyRect.Center.Y - size / 2;

        canvas.StrokeSize = LineWidth;
        canvas.StrokeLineCap = LineCap.Round;

        canvas.StrokeColor = TrackColor;
        canvas.DrawEllipse(x, y, size, size);

        var progress = (float)Math.Clamp(Progress, 0, 1);

        // Almost nothing played yet: a round line end alone would look like a stray dot
        if (!ShowProgress || progress < 0.005f) return;

        canvas.StrokeColor = RingColor;

        if (progress > 0.995f)
        {
            canvas.DrawEllipse(x, y, size, size);
        }
        else
        {
            // 90 degrees is the top of the circle, and the angle gets smaller clockwise
            canvas.DrawArc(x, y, size, size, 90, 90 - progress * 360, clockwise: true, closed: false);
        }
    }
}
