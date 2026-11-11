using System.Windows.Media;

namespace graphics_engine;

/// <summary>
/// Provides cached, frozen brushes and pens for high-performance immediate-mode viewport and gizmo rendering.
/// </summary>
public static class ViewportResources
{
    /// <summary>
    /// Dark modern editor viewport background brush (#1E1E1E).
    /// </summary>
    public static readonly Brush BackgroundBrush = CreateFrozenBrush(Color.FromRgb(0x1E, 0x1E, 0x1E));

    /// <summary>
    /// Cyan pen used to draw wireframe mesh edges (#00BCD4, 1.5px).
    /// </summary>
    public static readonly Pen WireframePen = CreateFrozenPen(Color.FromRgb(0x00, 0xBC, 0xD4), 1.5);

    /// <summary>
    /// Red pen for the +X transform gizmo axis (2.5px).
    /// </summary>
    public static readonly Pen XAxisPen = CreateFrozenPen(Colors.Red, 2.5);

    /// <summary>
    /// Green pen for the +Y transform gizmo axis (2.5px).
    /// </summary>
    public static readonly Pen YAxisPen = CreateFrozenPen(Colors.LimeGreen, 2.5);

    /// <summary>
    /// Blue pen for the +Z transform gizmo axis (2.5px).
    /// </summary>
    public static readonly Pen ZAxisPen = CreateFrozenPen(Colors.DodgerBlue, 2.5);

    /// <summary>
    /// Bright yellow pen used for hovered or actively dragged gizmo axes (3.2px).
    /// </summary>
    public static readonly Pen HighlightPen = CreateFrozenPen(Colors.Yellow, 3.2);

    /// <summary>
    /// Red brush for gizmo tips/handles.
    /// </summary>
    public static readonly Brush XAxisBrush = CreateFrozenBrush(Colors.Red);

    /// <summary>
    /// Green brush for gizmo tips/handles.
    /// </summary>
    public static readonly Brush YAxisBrush = CreateFrozenBrush(Colors.LimeGreen);

    /// <summary>
    /// Blue brush for gizmo tips/handles.
    /// </summary>
    public static readonly Brush ZAxisBrush = CreateFrozenBrush(Colors.DodgerBlue);

    /// <summary>
    /// Bright yellow brush for hovered or active gizmo tips/handles.
    /// </summary>
    public static readonly Brush HighlightBrush = CreateFrozenBrush(Colors.Yellow);

    /// <summary>
    /// Creates and freezes a <see cref="SolidColorBrush"/> for the given color.
    /// </summary>
    public static Brush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    /// <summary>
    /// Creates and freezes a <see cref="Pen"/> with the specified color and thickness.
    /// </summary>
    public static Pen CreateFrozenPen(Color color, double thickness)
    {
        var brush = CreateFrozenBrush(color);
        var pen = new Pen(brush, thickness);
        pen.Freeze();
        return pen;
    }
}
