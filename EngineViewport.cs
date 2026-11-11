using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace graphics_engine;

/// <summary>
/// A high-performance WPF viewport control hosting a 3D wireframe scene using immediate-mode <see cref="DrawingVisual"/> rendering.
/// Focuses strictly on visual hosting, input dispatch, and transform coordination.
/// </summary>
public class EngineViewport : FrameworkElement
{
    private const float DefaultCubeSize = 180f;
    private const float DefaultCubeZ = -400f;
    private const float KeyPanStep = 10f;
    private const float WheelZStep = 25f;

    /// <summary>
    /// The maximum allowed Z position for the scene centroid (strictly behind the screen z &lt; 0)
    /// to prevent the object from piercing the screen plane (z = 0) or the observer (z = 800).
    /// </summary>
    public const float MaxCentroidZ = 700f;

    private readonly DrawingVisual _drawingVisual = new();
    private readonly TransformGizmo _gizmo = new();
    private WireframeScene? _scene;

    private bool _isDragging;
    private Point _lastMousePosition;
    private GizmoAxis _hoveredAxis = GizmoAxis.None;
    private GizmoAxis _activeAxis = GizmoAxis.None;

    /// <summary>
    /// Occurs when the scene transforms change or the viewport re-renders, providing updated centroid information.
    /// </summary>
    public event EventHandler? SceneChanged;

    /// <summary>
    /// Identifies the <see cref="Mode"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
        nameof(Mode),
        typeof(TransformMode),
        typeof(EngineViewport),
        new FrameworkPropertyMetadata(TransformMode.None, FrameworkPropertyMetadataOptions.AffectsRender, OnModeChanged));

    /// <summary>
    /// Gets or sets the active editor transformation mode (e.g., None, Translate, Rotate, Scale).
    /// </summary>
    public TransformMode Mode
    {
        get => (TransformMode)GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// Alias for <see cref="Mode"/> to support editor manipulation modes.
    /// </summary>
    public TransformMode TransformMode
    {
        get => Mode;
        set => Mode = value;
    }

    /// <summary>
    /// Gets or sets the axis currently hovered by the mouse pointer.
    /// </summary>
    public GizmoAxis HoveredAxis
    {
        get => _hoveredAxis;
        set
        {
            _hoveredAxis = value;
            RenderFrame();
        }
    }

    /// <summary>
    /// Gets or sets the axis currently active / locked for dragging.
    /// </summary>
    public GizmoAxis ActiveAxis
    {
        get => _activeAxis;
        set
        {
            _activeAxis = value;
            RenderFrame();
        }
    }

    /// <summary>
    /// Gets or sets the active 3D wireframe scene rendered in the viewport.
    /// </summary>
    public WireframeScene? Scene
    {
        get => _scene;
        set
        {
            _scene = value;
            RenderFrame();
            SceneChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Gets the underlying <see cref="DrawingVisual"/> used for low-level visual rendering.
    /// </summary>
    public DrawingVisual DrawingVisual => _drawingVisual;

    /// <summary>
    /// Initializes a new instance of the <see cref="EngineViewport"/> class.
    /// </summary>
    public EngineViewport()
    {
        ClipToBounds = true;
        Focusable = true;

        AddVisualChild(_drawingVisual);
        AddLogicalChild(_drawingVisual);

        Loaded += (_, _) => EnsureSceneInitialized();
        SizeChanged += OnSizeChanged;
    }

    /// <inheritdoc/>
    protected override int VisualChildrenCount => 1;

    /// <inheritdoc/>
    protected override Visual GetVisualChild(int index) =>
        index == 0 ? _drawingVisual : throw new ArgumentOutOfRangeException(nameof(index));

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 800 : availableSize.Width;
        var height = double.IsInfinity(availableSize.Height) ? 600 : availableSize.Height;
        return new Size(width, height);
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.NewSize is { Width: > 0, Height: > 0 })
        {
            if (_scene == null)
            {
                InitializeScene();
            }
            else
            {
                RenderFrame();
            }
        }
    }

    private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is EngineViewport viewport)
        {
            viewport._hoveredAxis = GizmoAxis.None;
            viewport._activeAxis = GizmoAxis.None;
            viewport.Cursor = Cursors.Arrow;
            viewport.RenderFrame();
            viewport.SceneChanged?.Invoke(viewport, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Handles keyboard hotkeys for mode switching and scene translation.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (HandleKeyDown(e.Key))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Processes a key press for hotkey switching and keyboard navigation.
    /// </summary>
    /// <param name="key">The key pressed.</param>
    /// <returns><c>true</c> if the key was handled; otherwise, <c>false</c>.</returns>
    public bool HandleKeyDown(Key key)
    {
        switch (key)
        {
            case Key.Q:
                Mode = TransformMode.None;
                return true;

            case Key.W:
                Mode = TransformMode.Translate;
                return true;

            case Key.E:
                Mode = TransformMode.Rotate;
                return true;

            case Key.R:
                Mode = TransformMode.Scale;
                return true;

            case Key.Left:
                TranslateScene(-KeyPanStep, 0f, 0f);
                return true;

            case Key.Right:
                TranslateScene(KeyPanStep, 0f, 0f);
                return true;

            case Key.Up:
                TranslateScene(0f, -KeyPanStep, 0f);
                return true;

            case Key.Down:
                TranslateScene(0f, KeyPanStep, 0f);
                return true;

            default:
                return false;
        }
    }

    /// <summary>
    /// Begins mouse drag operations, captures mouse focus, and detects clicked gizmo axis handles.
    /// </summary>
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        Focus();

        _isDragging = true;
        _lastMousePosition = e.GetPosition(this);
        _activeAxis = Mode != TransformMode.None ? HitTestGizmo(_lastMousePosition) : GizmoAxis.None;

        CaptureMouse();
        RenderFrame();
        e.Handled = true;
    }

    /// <summary>
    /// Ends mouse drag operations, releases mouse capture, and resets the active gizmo axis.
    /// </summary>
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);

        if (_isDragging)
        {
            _isDragging = false;
            _activeAxis = GizmoAxis.None;
            ReleaseMouseCapture();

            _hoveredAxis = Mode != TransformMode.None ? HitTestGizmo(e.GetPosition(this)) : GizmoAxis.None;
            Cursor = _hoveredAxis != GizmoAxis.None ? Cursors.Hand : Cursors.Arrow;

            RenderFrame();
            e.Handled = true;
        }
    }

    /// <summary>
    /// Handles mouse movement for hover hit-testing and axis-constrained or free transformations.
    /// </summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        if (_scene == null)
        {
            return;
        }

        var currentPosition = e.GetPosition(this);

        if (!_isDragging)
        {
            if (Mode != TransformMode.None)
            {
                var hitAxis = HitTestGizmo(currentPosition);
                if (hitAxis != _hoveredAxis)
                {
                    _hoveredAxis = hitAxis;
                    Cursor = _hoveredAxis != GizmoAxis.None ? Cursors.Hand : Cursors.Arrow;
                    RenderFrame();
                }
            }
            return;
        }

        var delta = currentPosition - _lastMousePosition;
        _lastMousePosition = currentPosition;

        ApplyMouseDrag((float)delta.X, (float)delta.Y);
        e.Handled = true;
    }

    /// <summary>
    /// Resets the hover state when the mouse cursor leaves the viewport boundaries.
    /// </summary>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        if (!_isDragging && _hoveredAxis != GizmoAxis.None)
        {
            _hoveredAxis = GizmoAxis.None;
            Cursor = Cursors.Arrow;
            RenderFrame();
        }
    }

    /// <summary>
    /// Handles mouse wheel scrolling to adjust Z translation.
    /// </summary>
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);

        var dz = (e.Delta / 120f) * WheelZStep;
        TranslateScene(0f, 0f, dz);
        e.Handled = true;
    }

    /// <summary>
    /// Applies a mouse drag delta according to the current mode and active locked axis.
    /// </summary>
    /// <param name="dx">Delta X in pixels.</param>
    /// <param name="dy">Delta Y in pixels.</param>
    public void ApplyMouseDrag(float dx, float dy)
    {
        if (_scene == null)
        {
            return;
        }

        if (_activeAxis != GizmoAxis.None)
        {
            ApplyAxisDrag(_activeAxis, dx, dy);
            return;
        }

        // Generic free drag when no axis is locked
        switch (Mode)
        {
            case TransformMode.Translate:
                _scene.Translate(dx, -dy, 0f);
                RenderFrame();
                SceneChanged?.Invoke(this, EventArgs.Empty);
                break;

            case TransformMode.Rotate:
                _scene.RotateOy(dx * 0.5f);
                _scene.RotateOx(dy * 0.5f);
                RenderFrame();
                SceneChanged?.Invoke(this, EventArgs.Empty);
                break;

            case TransformMode.Scale:
                var delta = dx - dy;
                var factor = 1f + (delta * 0.01f);
                if (factor > 0.001f)
                {
                    _scene.Scale(factor, factor, factor);
                    RenderFrame();
                    SceneChanged?.Invoke(this, EventArgs.Empty);
                }
                break;

            case TransformMode.None:
            default:
                break;
        }
    }

    /// <summary>
    /// Applies an axis-locked drag along the specified <paramref name="axis"/>.
    /// </summary>
    /// <param name="axis">The locked gizmo axis.</param>
    /// <param name="dx">Delta X in pixels.</param>
    /// <param name="dy">Delta Y in pixels.</param>
    public void ApplyAxisDrag(GizmoAxis axis, float dx, float dy)
    {
        if (_scene == null || axis == GizmoAxis.None)
        {
            return;
        }

        var dir = GetAxisScreenDirection(axis);
        var proj = dx * dir.X + dy * dir.Y;

        switch (Mode)
        {
            case TransformMode.Translate:
                switch (axis)
                {
                    case GizmoAxis.X:
                        _scene.Translate(proj, 0f, 0f);
                        break;
                    case GizmoAxis.Y:
                        // dir.Y is negative for upward tip, so dragging down (dy > 0) yields proj < 0,
                        // translating 3D Y negatively (downward on screen)
                        _scene.Translate(0f, proj, 0f);
                        break;
                    case GizmoAxis.Z:
                        TranslateScene(0f, 0f, proj);
                        break;
                }
                RenderFrame();
                SceneChanged?.Invoke(this, EventArgs.Empty);
                break;

            case TransformMode.Rotate:
                switch (axis)
                {
                    case GizmoAxis.X:
                        _scene.RotateOx((dy != 0f ? dy : -dx) * 0.5f);
                        break;
                    case GizmoAxis.Y:
                        _scene.RotateOy((dx != 0f ? dx : dy) * 0.5f);
                        break;
                    case GizmoAxis.Z:
                        _scene.RotateOz((dx != 0f ? dx : -dy) * 0.5f);
                        break;
                }
                RenderFrame();
                SceneChanged?.Invoke(this, EventArgs.Empty);
                break;

            case TransformMode.Scale:
                var scaleFactor = 1f + (proj * 0.01f);
                if (scaleFactor > 0.001f)
                {
                    switch (axis)
                    {
                        case GizmoAxis.X:
                            _scene.Scale(scaleFactor, 1f, 1f);
                            break;
                        case GizmoAxis.Y:
                            _scene.Scale(1f, scaleFactor, 1f);
                            break;
                        case GizmoAxis.Z:
                            _scene.Scale(1f, 1f, scaleFactor);
                            break;
                    }
                    RenderFrame();
                    SceneChanged?.Invoke(this, EventArgs.Empty);
                }
                break;

            case TransformMode.None:
            default:
                break;
        }
    }

    /// <summary>
    /// Translates the scene along the given offsets and updates rendering and state.
    /// Guards Z translation so the scene centroid does not exceed <see cref="MaxCentroidZ"/>.
    /// </summary>
    public void TranslateScene(float dx, float dy, float dz)
    {
        if (_scene == null)
        {
            return;
        }

        if (dz > 0f && _scene.Centroid.Z + dz > MaxCentroidZ)
        {
            dz = MathF.Max(0f, MaxCentroidZ - _scene.Centroid.Z);
        }

        _scene.Translate(dx, dy, dz);
        RenderFrame();
        SceneChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Performs screen-space hit-testing of gizmo handles against a 2D mouse position.
    /// </summary>
    public GizmoAxis HitTestGizmo(Point mousePosition) => _gizmo.HitTest(mousePosition, _scene, Mode);

    /// <summary>
    /// Computes the normalized 2D screen direction vector of the given 3D axis.
    /// </summary>
    public (float X, float Y) GetAxisScreenDirection(GizmoAxis axis) => _gizmo.GetAxisScreenDirection(axis, _scene);

    /// <summary>
    /// Ensures a default wireframe scene is initialized centered in front of the viewer pupil.
    /// </summary>
    public void EnsureSceneInitialized()
    {
        if (_scene == null)
        {
            InitializeScene();
        }
    }

    /// <summary>
    /// Initializes or resets the <see cref="WireframeScene"/> with a default cube centered in front of the viewer pupil.
    /// </summary>
    public void InitializeScene()
    {
        var width = GetCurrentWidth();
        var height = GetCurrentHeight();

        if (width <= 0 || height <= 0)
        {
            return;
        }

        var (vertices, edges) = MeshFactory.CreateHouse(
            width / 2f,
            height / 2f,
            DefaultCubeZ,
            200f,
            160f,
            300f
        );

        _scene = new WireframeScene(width, height, vertices, edges);
        RenderFrame();
        SceneChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Renders the current frame immediately into the underlying <see cref="DrawingVisual"/>.
    /// </summary>
    public void RenderFrame()
    {
        var width = GetCurrentWidth();
        var height = GetCurrentHeight();

        if (width <= 0 || height <= 0)
        {
            return;
        }

        using var dc = _drawingVisual.RenderOpen();

        // 1. Clear background
        dc.DrawRectangle(ViewportResources.BackgroundBrush, null, new Rect(0, 0, width, height));

        if (_scene == null)
        {
            return;
        }
        
        // 2. Clip each edge in 3D against the screen plan, project and draw
        var visibleEdges = _scene.GetClippedProjectedEdges();
        
        foreach (var (start, end) in visibleEdges)
        {
            dc.DrawLine(ViewportResources.WireframePen,
                new Point(start.X, start.Y),
                new Point(end.X, end.Y));
        }

        // 3. Project and draw mode-specific 3D Transform Gizmo at the centroid
        if (Mode != TransformMode.None)
        {
            _gizmo.Draw(dc, _scene, Mode, _activeAxis, _hoveredAxis);
        }
    }

    private float GetCurrentWidth()
    {
        if (ActualWidth > 0) return (float)ActualWidth;
        if (!double.IsNaN(Width) && Width > 0) return (float)Width;
        return 0f;
    }

    private float GetCurrentHeight()
    {
        if (ActualHeight > 0) return (float)ActualHeight;
        if (!double.IsNaN(Height) && Height > 0) return (float)Height;
        return 0f;
    }
}
