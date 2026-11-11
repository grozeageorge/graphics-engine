using System.Windows;
using System.Windows.Media;

namespace graphics_engine;

/// <summary>
/// Encapsulates the geometry generation, immediate-mode drawing, and screen-space hit-testing
/// for 3D transform gizmos (Translate, Rotate, and Scale).
/// </summary>
public class TransformGizmo
{
    /// <summary>
    /// Default shaft length for translate and scale gizmo axes.
    /// </summary>
    public const float Length = 65f;

    /// <summary>
    /// Default radius for rotate gizmo orbit rings.
    /// </summary>
    public const float RingRadius = 55f;

    /// <summary>
    /// Screen-space pixel tolerance for gizmo handle and ring hit-testing.
    /// </summary>
    public const float HitTolerance = 14f;

    /// <summary>
    /// Projects and draws mode-specific 3D transform gizmo visuals at the scene centroid.
    /// </summary>
    /// <param name="dc">The target <see cref="DrawingContext"/>.</param>
    /// <param name="scene">The active wireframe scene.</param>
    /// <param name="mode">The current editor transform mode.</param>
    /// <param name="activeAxis">The currently locked/dragged axis.</param>
    /// <param name="hoveredAxis">The currently hovered axis.</param>
    public void Draw(DrawingContext dc, WireframeScene scene, TransformMode mode, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        var centroid = scene.Centroid;

        switch (mode)
        {
            case TransformMode.Translate:
                DrawTranslateGizmo(dc, scene, centroid, activeAxis, hoveredAxis);
                break;

            case TransformMode.Rotate:
                DrawRotateGizmo(dc, scene, centroid, activeAxis, hoveredAxis);
                break;

            case TransformMode.Scale:
                DrawScaleGizmo(dc, scene, centroid, activeAxis, hoveredAxis);
                break;

            default:
                break;
        }
    }

    private void DrawTranslateGizmo(DrawingContext dc, WireframeScene scene, Vector3 centroid, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        var originProj = scene.ProjectPointPerspective(centroid);
        var originPoint = new Point(originProj.X, originProj.Y);

        var xTip = centroid + new Vector3(Length, 0f, 0f);
        var yTip = centroid + new Vector3(0f, Length, 0f);
        var zTip = centroid + new Vector3(0f, 0f, Length);

        var xTipProj = scene.ProjectPointPerspective(xTip);
        var yTipProj = scene.ProjectPointPerspective(yTip);
        var zTipProj = scene.ProjectPointPerspective(zTip);

        var xPoint = new Point(xTipProj.X, xTipProj.Y);
        var yPoint = new Point(yTipProj.X, yTipProj.Y);
        var zPoint = new Point(zTipProj.X, zTipProj.Y);

        var penX = GetAxisPen(GizmoAxis.X, activeAxis, hoveredAxis);
        var penY = GetAxisPen(GizmoAxis.Y, activeAxis, hoveredAxis);
        var penZ = GetAxisPen(GizmoAxis.Z, activeAxis, hoveredAxis);

        // Axis Shafts
        dc.DrawLine(penX, originPoint, xPoint);
        dc.DrawLine(penY, originPoint, yPoint);
        dc.DrawLine(penZ, originPoint, zPoint);

        // 3D Arrowhead cones at tips
        DrawArrowHead(dc, scene, xTip, new Vector3(-12f, 0f, 0f), new Vector3(0f, 4f, 0f), new Vector3(0f, 0f, 4f), penX);
        DrawArrowHead(dc, scene, yTip, new Vector3(0f, -12f, 0f), new Vector3(4f, 0f, 0f), new Vector3(0f, 0f, 4f), penY);
        DrawArrowHead(dc, scene, zTip, new Vector3(0f, 0f, -12f), new Vector3(4f, 0f, 0f), new Vector3(0f, 4f, 0f), penZ);
    }

    private static void DrawArrowHead(DrawingContext dc, WireframeScene scene, Vector3 tip, Vector3 backOffset, Vector3 side1, Vector3 side2, Pen pen)
    {
        var tipProj = scene.ProjectPointPerspective(tip);
        var tipPoint = new Point(tipProj.X, tipProj.Y);

        var baseCenter = tip + backOffset;
        var p1 = scene.ProjectPointPerspective(baseCenter + side1);
        var p2 = scene.ProjectPointPerspective(baseCenter - side1);
        var p3 = scene.ProjectPointPerspective(baseCenter + side2);
        var p4 = scene.ProjectPointPerspective(baseCenter - side2);

        var pt1 = new Point(p1.X, p1.Y);
        var pt2 = new Point(p2.X, p2.Y);
        var pt3 = new Point(p3.X, p3.Y);
        var pt4 = new Point(p4.X, p4.Y);

        dc.DrawLine(pen, tipPoint, pt1);
        dc.DrawLine(pen, tipPoint, pt2);
        dc.DrawLine(pen, tipPoint, pt3);
        dc.DrawLine(pen, tipPoint, pt4);

        dc.DrawLine(pen, pt1, pt3);
        dc.DrawLine(pen, pt3, pt2);
        dc.DrawLine(pen, pt2, pt4);
        dc.DrawLine(pen, pt4, pt1);
    }

    private void DrawRotateGizmo(DrawingContext dc, WireframeScene scene, Vector3 centroid, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        const int segments = 36;
        const float step = (MathF.PI * 2f) / segments;

        var penX = GetAxisPen(GizmoAxis.X, activeAxis, hoveredAxis);
        var penY = GetAxisPen(GizmoAxis.Y, activeAxis, hoveredAxis);
        var penZ = GetAxisPen(GizmoAxis.Z, activeAxis, hoveredAxis);

        for (int i = 0; i < segments; i++)
        {
            var a1 = i * step;
            var a2 = (i + 1) * step;

            // Ox orbit ring (YZ-plane, Red / Highlight)
            var px1 = scene.ProjectPointPerspective(centroid + new Vector3(0f, RingRadius * MathF.Cos(a1), RingRadius * MathF.Sin(a1)));
            var px2 = scene.ProjectPointPerspective(centroid + new Vector3(0f, RingRadius * MathF.Cos(a2), RingRadius * MathF.Sin(a2)));
            dc.DrawLine(penX, new Point(px1.X, px1.Y), new Point(px2.X, px2.Y));

            // Oy orbit ring (XZ-plane, Green / Highlight)
            var py1 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a1), 0f, RingRadius * MathF.Sin(a1)));
            var py2 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a2), 0f, RingRadius * MathF.Sin(a2)));
            dc.DrawLine(penY, new Point(py1.X, py1.Y), new Point(py2.X, py2.Y));

            // Oz orbit ring (XY-plane, Blue / Highlight)
            var pz1 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a1), RingRadius * MathF.Sin(a1), 0f));
            var pz2 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a2), RingRadius * MathF.Sin(a2), 0f));
            dc.DrawLine(penZ, new Point(pz1.X, pz1.Y), new Point(pz2.X, pz2.Y));
        }
    }

    private void DrawScaleGizmo(DrawingContext dc, WireframeScene scene, Vector3 centroid, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        var originProj = scene.ProjectPointPerspective(centroid);
        var originPoint = new Point(originProj.X, originProj.Y);

        var xTip = centroid + new Vector3(Length, 0f, 0f);
        var yTip = centroid + new Vector3(0f, Length, 0f);
        var zTip = centroid + new Vector3(0f, 0f, Length);

        var xTipProj = scene.ProjectPointPerspective(xTip);
        var yTipProj = scene.ProjectPointPerspective(yTip);
        var zTipProj = scene.ProjectPointPerspective(zTip);

        var xPoint = new Point(xTipProj.X, xTipProj.Y);
        var yPoint = new Point(yTipProj.X, yTipProj.Y);
        var zPoint = new Point(zTipProj.X, zTipProj.Y);

        var penX = GetAxisPen(GizmoAxis.X, activeAxis, hoveredAxis);
        var penY = GetAxisPen(GizmoAxis.Y, activeAxis, hoveredAxis);
        var penZ = GetAxisPen(GizmoAxis.Z, activeAxis, hoveredAxis);

        // Shafts
        dc.DrawLine(penX, originPoint, xPoint);
        dc.DrawLine(penY, originPoint, yPoint);
        dc.DrawLine(penZ, originPoint, zPoint);

        // 3D wireframe boxes at tips
        DrawTipBox(dc, scene, xTip, 4.5f, penX);
        DrawTipBox(dc, scene, yTip, 4.5f, penY);
        DrawTipBox(dc, scene, zTip, 4.5f, penZ);
    }

    private static void DrawTipBox(DrawingContext dc, WireframeScene scene, Vector3 center, float s, Pen pen)
    {
        var v0 = scene.ProjectPointPerspective(center + new Vector3(-s, -s, -s));
        var v1 = scene.ProjectPointPerspective(center + new Vector3(s, -s, -s));
        var v2 = scene.ProjectPointPerspective(center + new Vector3(s, s, -s));
        var v3 = scene.ProjectPointPerspective(center + new Vector3(-s, s, -s));
        var v4 = scene.ProjectPointPerspective(center + new Vector3(-s, -s, s));
        var v5 = scene.ProjectPointPerspective(center + new Vector3(s, -s, s));
        var v6 = scene.ProjectPointPerspective(center + new Vector3(s, s, s));
        var v7 = scene.ProjectPointPerspective(center + new Vector3(-s, s, s));

        Point P(Vector3 v) => new(v.X, v.Y);

        // Bottom face
        dc.DrawLine(pen, P(v0), P(v1));
        dc.DrawLine(pen, P(v1), P(v2));
        dc.DrawLine(pen, P(v2), P(v3));
        dc.DrawLine(pen, P(v3), P(v0));

        // Top face
        dc.DrawLine(pen, P(v4), P(v5));
        dc.DrawLine(pen, P(v5), P(v6));
        dc.DrawLine(pen, P(v6), P(v7));
        dc.DrawLine(pen, P(v7), P(v4));

        // Pillars
        dc.DrawLine(pen, P(v0), P(v4));
        dc.DrawLine(pen, P(v1), P(v5));
        dc.DrawLine(pen, P(v2), P(v6));
        dc.DrawLine(pen, P(v3), P(v7));
    }

    /// <summary>
    /// Performs screen-space hit-testing of gizmo handles against a 2D mouse position.
    /// </summary>
    /// <param name="mousePosition">The mouse position in viewport coordinates.</param>
    /// <param name="scene">The active wireframe scene.</param>
    /// <param name="mode">The current editor transform mode.</param>
    /// <returns>The detected <see cref="GizmoAxis"/>, or <see cref="GizmoAxis.None"/> if no handle is within tolerance.</returns>
    public GizmoAxis HitTest(Point mousePosition, WireframeScene? scene, TransformMode mode)
    {
        if (scene == null || mode == TransformMode.None)
        {
            return GizmoAxis.None;
        }

        var centroid = scene.Centroid;

        if (mode == TransformMode.Rotate)
        {
            return HitTestRotateGizmo(mousePosition, scene, centroid);
        }

        // Translate or Scale mode: hit-test shafts and tips
        var originProj = scene.ProjectPointPerspective(centroid);
        var origin2D = new Point(originProj.X, originProj.Y);

        var xTipProj = scene.ProjectPointPerspective(centroid + new Vector3(Length, 0f, 0f));
        var yTipProj = scene.ProjectPointPerspective(centroid + new Vector3(0f, Length, 0f));
        var zTipProj = scene.ProjectPointPerspective(centroid + new Vector3(0f, 0f, Length));

        var xTip2D = new Point(xTipProj.X, xTipProj.Y);
        var yTip2D = new Point(yTipProj.X, yTipProj.Y);
        var zTip2D = new Point(zTipProj.X, zTipProj.Y);

        var distX = DistanceToSegment(mousePosition, origin2D, xTip2D);
        var distY = DistanceToSegment(mousePosition, origin2D, yTip2D);
        var distZ = DistanceToSegment(mousePosition, origin2D, zTip2D);

        var min = distX;
        var closest = GizmoAxis.X;

        if (distY < min)
        {
            min = distY;
            closest = GizmoAxis.Y;
        }

        if (distZ < min)
        {
            min = distZ;
            closest = GizmoAxis.Z;
        }

        return min <= HitTolerance ? closest : GizmoAxis.None;
    }

    private static GizmoAxis HitTestRotateGizmo(Point mousePosition, WireframeScene scene, Vector3 centroid)
    {
        const int segments = 36;
        const float step = (MathF.PI * 2f) / segments;

        var minX = float.MaxValue;
        var minY = float.MaxValue;
        var minZ = float.MaxValue;

        for (int i = 0; i < segments; i++)
        {
            var a1 = i * step;
            var a2 = (i + 1) * step;

            // Ox (YZ plane)
            var px1 = scene.ProjectPointPerspective(centroid + new Vector3(0f, RingRadius * MathF.Cos(a1), RingRadius * MathF.Sin(a1)));
            var px2 = scene.ProjectPointPerspective(centroid + new Vector3(0f, RingRadius * MathF.Cos(a2), RingRadius * MathF.Sin(a2)));
            minX = MathF.Min(minX, DistanceToSegment(mousePosition, new Point(px1.X, px1.Y), new Point(px2.X, px2.Y)));

            // Oy (XZ plane)
            var py1 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a1), 0f, RingRadius * MathF.Sin(a1)));
            var py2 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a2), 0f, RingRadius * MathF.Sin(a2)));
            minY = MathF.Min(minY, DistanceToSegment(mousePosition, new Point(py1.X, py1.Y), new Point(py2.X, py2.Y)));

            // Oz (XY plane)
            var pz1 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a1), RingRadius * MathF.Sin(a1), 0f));
            var pz2 = scene.ProjectPointPerspective(centroid + new Vector3(RingRadius * MathF.Cos(a2), RingRadius * MathF.Sin(a2), 0f));
            minZ = MathF.Min(minZ, DistanceToSegment(mousePosition, new Point(pz1.X, pz1.Y), new Point(pz2.X, pz2.Y)));
        }

        var min = minX;
        var closest = GizmoAxis.X;

        if (minY < min)
        {
            min = minY;
            closest = GizmoAxis.Y;
        }

        if (minZ < min)
        {
            min = minZ;
            closest = GizmoAxis.Z;
        }

        return min <= HitTolerance ? closest : GizmoAxis.None;
    }

    /// <summary>
    /// Computes the normalized 2D screen direction vector of the given 3D axis.
    /// </summary>
    public (float X, float Y) GetAxisScreenDirection(GizmoAxis axis, WireframeScene? scene)
    {
        if (scene == null)
        {
            return (1f, 0f);
        }

        var centroid = scene.Centroid;
        var originProj = scene.ProjectPointPerspective(centroid);

        var offset = axis switch
        {
            GizmoAxis.X => new Vector3(Length, 0f, 0f),
            GizmoAxis.Y => new Vector3(0f, Length, 0f),
            GizmoAxis.Z => new Vector3(0f, 0f, Length),
            _ => Vector3.Zero
        };

        var tipProj = scene.ProjectPointPerspective(centroid + offset);
        var vx = tipProj.X - originProj.X;
        var vy = tipProj.Y - originProj.Y;
        var len = MathF.Sqrt(vx * vx + vy * vy);

        if (len > 1e-3f)
        {
            return (vx / len, vy / len);
        }

        // Fallbacks for degenerate projections (e.g. looking straight down Z at pupil center)
        return axis switch
        {
            GizmoAxis.X => (1f, 0f),
            GizmoAxis.Y => (0f, -1f),
            GizmoAxis.Z => (0f, -1f),
            _ => (1f, 0f)
        };
    }

    /// <summary>
    /// Calculates the minimum perpendicular distance from a 2D point to a line segment.
    /// </summary>
    public static float DistanceToSegment(Point p, Point a, Point b)
    {
        var dx = (float)(b.X - a.X);
        var dy = (float)(b.Y - a.Y);
        var lenSq = dx * dx + dy * dy;

        if (lenSq < 1e-4f)
        {
            var px = (float)(p.X - a.X);
            var py = (float)(p.Y - a.Y);
            return MathF.Sqrt(px * px + py * py);
        }

        var t = ((float)(p.X - a.X) * dx + (float)(p.Y - a.Y) * dy) / lenSq;
        t = Math.Clamp(t, 0f, 1f);

        var projX = (float)a.X + t * dx;
        var projY = (float)a.Y + t * dy;

        var diffX = (float)p.X - projX;
        var diffY = (float)p.Y - projY;

        return MathF.Sqrt(diffX * diffX + diffY * diffY);
    }

    private static Pen GetAxisPen(GizmoAxis axis, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        if (activeAxis == axis || (activeAxis == GizmoAxis.None && hoveredAxis == axis))
        {
            return ViewportResources.HighlightPen;
        }

        return axis switch
        {
            GizmoAxis.X => ViewportResources.XAxisPen,
            GizmoAxis.Y => ViewportResources.YAxisPen,
            GizmoAxis.Z => ViewportResources.ZAxisPen,
            _ => ViewportResources.WireframePen
        };
    }

    private static Brush GetAxisBrush(GizmoAxis axis, GizmoAxis activeAxis, GizmoAxis hoveredAxis)
    {
        if (activeAxis == axis || (activeAxis == GizmoAxis.None && hoveredAxis == axis))
        {
            return ViewportResources.HighlightBrush;
        }

        return axis switch
        {
            GizmoAxis.X => ViewportResources.XAxisBrush,
            GizmoAxis.Y => ViewportResources.YAxisBrush,
            GizmoAxis.Z => ViewportResources.ZAxisBrush,
            _ => Brushes.White
        };
    }
}
