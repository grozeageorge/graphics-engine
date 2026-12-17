using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace graphics_engine.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class EngineViewportTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public void Viewport_InitializesWithDefaultModeAndVisualChild()
    {
        var viewport = new EngineViewport();

        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.None));
        Assert.That(viewport.TransformMode, Is.EqualTo(TransformMode.None));
        Assert.That(viewport.HoveredAxis, Is.EqualTo(GizmoAxis.None));
        Assert.That(viewport.ActiveAxis, Is.EqualTo(GizmoAxis.None));
        Assert.That(viewport.DrawingVisual, Is.Not.Null);
    }

    [Test]
    public void InitializeScene_CreatesHouseCenteredInFrontOfPupil()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };

        viewport.InitializeScene(WireframeExample.House);

        Assert.That(viewport.Scene, Is.Not.Null);
        var centroid = viewport.Scene!.Centroid;

        Assert.That(centroid.X, Is.EqualTo(400f).Within(Tolerance));
        Assert.That(centroid.Y, Is.EqualTo(316.3636f).Within(1e-3f));
        Assert.That(centroid.Z, Is.EqualTo(-318.1818f).Within(1e-3f));
        Assert.That(viewport.Scene.Edges.Count, Is.EqualTo(29));
    }

    [Test]
    public void InitializeScene_WithoutSelectionDefaultsToEllipsoid()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };

        viewport.InitializeScene();

        Assert.That(viewport.Scene, Is.Not.Null);
        Assert.That(viewport.Scene!.Edges.Count, Is.EqualTo(1300));
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(400f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(300f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(-400f).Within(1e-3f));
    }

    [TestCase(WireframeExample.Helix, 25)]
    [TestCase(WireframeExample.Spiral, 25)]
    [TestCase(WireframeExample.Ellipsoid, 1300)]
    [TestCase(WireframeExample.Saddle, 1300)]
    public void InitializeScene_CreatesSelectedParametricExample(WireframeExample example, int expectedEdgeCount)
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };

        viewport.InitializeScene(example);

        Assert.That(viewport.Scene, Is.Not.Null);
        Assert.That(viewport.Scene!.Edges.Count, Is.EqualTo(expectedEdgeCount));
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(400f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(300f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(-400f).Within(1e-3f));
    }

    [Test]
    public void InitializeScene_SaddleStartsRotatedNinetyDegreesAroundYAxis()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };

        viewport.InitializeScene(WireframeExample.Saddle, 20);

        var (vertices, edges) = MeshFactory.CreateSaddle(m: 20, n: 20);
        var centroid = vertices.Aggregate(Vector3.Zero, (sum, vertex) => sum + vertex) * (1f / vertices.Count);
        var target = new Vector3(400f, 300f, -400f);
        for (var i = 0; i < vertices.Count; i++)
        {
            vertices[i] = vertices[i] + target - centroid;
        }

        var expectedScene = new WireframeScene(800, 600, vertices, edges);
        expectedScene.RotateOy(90f);
        var expectedProjection = expectedScene.ProjectScenePerspective();
        var actualProjection = viewport.Scene!.ProjectScenePerspective();

        Assert.That(actualProjection.Count, Is.EqualTo(expectedProjection.Count));
        for (var i = 0; i < actualProjection.Count; i++)
        {
            Assert.That(actualProjection[i].X, Is.EqualTo(expectedProjection[i].X).Within(Tolerance));
            Assert.That(actualProjection[i].Y, Is.EqualTo(expectedProjection[i].Y).Within(Tolerance));
        }
    }

    [Test]
    public void InitializeScene_UsesSelectedEllipsoidResolution()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };

        viewport.InitializeScene(WireframeExample.Ellipsoid, 20);

        Assert.That(viewport.Scene, Is.Not.Null);
        Assert.That(viewport.Scene!.Edges.Count, Is.EqualTo(840));
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(400f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(300f).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(-400f).Within(1e-3f));
    }

    [Test]
    public void RenderFrame_WithAllTransformModes_RendersSuccessfully()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };

        viewport.InitializeScene();

        // 1. None (View mode, no gizmo)
        viewport.Mode = TransformMode.None;
        viewport.RenderFrame();
        Assert.That(viewport.DrawingVisual.Drawing, Is.Not.Null);

        // 2. Translate mode (Gizmo rendered)
        viewport.Mode = TransformMode.Translate;
        viewport.HoveredAxis = GizmoAxis.X;
        viewport.RenderFrame();
        Assert.That(viewport.DrawingVisual.Drawing, Is.Not.Null);

        // 3. Rotate mode (Gizmo rendered)
        viewport.Mode = TransformMode.Rotate;
        viewport.ActiveAxis = GizmoAxis.Y;
        viewport.RenderFrame();
        Assert.That(viewport.DrawingVisual.Drawing, Is.Not.Null);

        // 4. Scale mode (Gizmo rendered)
        viewport.Mode = TransformMode.Scale;
        viewport.HoveredAxis = GizmoAxis.Z;
        viewport.RenderFrame();
        Assert.That(viewport.DrawingVisual.Drawing, Is.Not.Null);
    }

    [Test]
    public void ModeProperty_SyncsWithTransformModeProperty()
    {
        var viewport = new EngineViewport();

        viewport.TransformMode = TransformMode.Rotate;
        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.Rotate));

        viewport.Mode = TransformMode.Scale;
        Assert.That(viewport.TransformMode, Is.EqualTo(TransformMode.Scale));
    }

    [Test]
    public void ModeChange_ResetsHoveredAndActiveAxes()
    {
        var viewport = new EngineViewport();
        viewport.HoveredAxis = GizmoAxis.X;
        viewport.ActiveAxis = GizmoAxis.Y;

        viewport.Mode = TransformMode.Translate;

        Assert.That(viewport.HoveredAxis, Is.EqualTo(GizmoAxis.None));
        Assert.That(viewport.ActiveAxis, Is.EqualTo(GizmoAxis.None));
    }

    [Test]
    public void HandleKeyDown_Hotkeys_SwitchModesCorrectly()
    {
        var viewport = new EngineViewport();

        Assert.That(viewport.HandleKeyDown(Key.W), Is.True);
        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.Translate));

        Assert.That(viewport.HandleKeyDown(Key.E), Is.True);
        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.Rotate));

        Assert.That(viewport.HandleKeyDown(Key.R), Is.True);
        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.Scale));

        Assert.That(viewport.HandleKeyDown(Key.Q), Is.True);
        Assert.That(viewport.Mode, Is.EqualTo(TransformMode.None));
    }

    [Test]
    public void HandleKeyDown_ArrowKeys_TranslateScene()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;

        // Arrow keys
        viewport.HandleKeyDown(Key.Right);
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X + 10f).Within(Tolerance));

        viewport.HandleKeyDown(Key.Left);
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));

        viewport.HandleKeyDown(Key.Down);
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y + 10f).Within(Tolerance));

        viewport.HandleKeyDown(Key.Up);
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_PageKeys_TranslateAlongZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;

        Assert.That(viewport.HandleKeyDown(Key.PageUp), Is.True);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z + 10f).Within(Tolerance));

        Assert.That(viewport.HandleKeyDown(Key.PageDown), Is.True);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_AltArrow_TranslatesAlongZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);
        var initialCentroid = viewport.Scene!.Centroid;

        Assert.That(viewport.HandleKeyDown(Key.System, ModifierKeys.Alt, Key.Up), Is.True);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z + 10f).Within(Tolerance));

        Assert.That(viewport.HandleKeyDown(Key.System, ModifierKeys.Alt, Key.Down), Is.True);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_ShiftArrow_RotatesAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;
        var initialProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];

        Assert.That(viewport.HandleKeyDown(Key.Right, ModifierKeys.Shift), Is.True);

        var rotatedProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
        Assert.That(rotatedProjectedPoint.X, Is.Not.EqualTo(initialProjectedPoint.X).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_AltShiftArrow_RotatesAroundZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;
        var initialProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];

        Assert.That(viewport.HandleKeyDown(Key.System, ModifierKeys.Alt | ModifierKeys.Shift, Key.Up), Is.True);

        var rotatedProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
        Assert.That(rotatedProjectedPoint.X, Is.Not.EqualTo(initialProjectedPoint.X).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_ControlArrow_ScalesAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;
        var initialProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];

        Assert.That(viewport.HandleKeyDown(Key.Right, ModifierKeys.Control), Is.True);

        var scaledProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
        Assert.That(scaledProjectedPoint.X, Is.Not.EqualTo(initialProjectedPoint.X).Within(Tolerance));
    }

    [Test]
    public void HandleKeyDown_AltControlArrow_ScalesAlongZAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;
        var initialProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];

        Assert.That(viewport.HandleKeyDown(Key.System, ModifierKeys.Alt | ModifierKeys.Control, Key.Up), Is.True);

        var scaledProjectedPoint = viewport.Scene.ProjectScenePerspective()[0];
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
        Assert.That(scaledProjectedPoint.X, Is.Not.EqualTo(initialProjectedPoint.X).Within(Tolerance));
    }

    [Test]
    public void SectionAnimation_MovesHouseThroughScreenPlaneAndReturnsIt()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600
        };
        viewport.InitializeScene(WireframeExample.House);
        var initialCentroid = viewport.Scene!.Centroid;

        Assert.That(viewport.StartSectionAnimation(), Is.True);
        Assert.That(viewport.IsSectionAnimationRunning, Is.True);

        viewport.AdvanceSectionAnimation(2f);
        Assert.That(viewport.Scene.GetMinZ(), Is.GreaterThan(0f));
        Assert.That(viewport.Scene.GetClippedProjectedEdges(), Is.Empty);

        viewport.AdvanceSectionAnimation(2f);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
        Assert.That(viewport.Scene.GetClippedProjectedEdges(), Has.Count.EqualTo(29));

        viewport.StopSectionAnimation();
        Assert.That(viewport.IsSectionAnimationRunning, Is.False);
    }

    [Test]
    public void ApplyMouseDrag_TranslateMode_FreeDrag_TranslatesScene()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Translate
        };
        viewport.InitializeScene();

        var initialCentroid = viewport.Scene!.Centroid;
        viewport.ApplyMouseDrag(15f, -25f);

        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X + 15f).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y + 25f).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
    }

    [Test]
    public void ApplyMouseDrag_RotateMode_FreeDrag_RotatesAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Rotate
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;
        viewport.ApplyMouseDrag(30f, 20f);

        // Rotation is around centroid, so centroid must remain invariant
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
    }

    [Test]
    public void ApplyMouseDrag_ScaleMode_FreeDrag_ScalesAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Scale
        };
        viewport.InitializeScene();

        var initialCentroid = viewport.Scene!.Centroid;
        viewport.ApplyMouseDrag(20f, 0f);

        // Scaling is around centroid, so centroid must remain invariant
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(1e-3f));
    }

    [Test]
    public void HitTestGizmo_TranslateMode_DetectsHandles()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600,
            Mode = TransformMode.Translate
        };
        viewport.InitializeScene();

        var centroid = viewport.Scene!.Centroid;

        // X-handle tip
        var xTipProj = viewport.Scene.ProjectPointPerspective(centroid + new Vector3(65f, 0f, 0f));
        Assert.That(viewport.HitTestGizmo(new Point(xTipProj.X, xTipProj.Y)), Is.EqualTo(GizmoAxis.X));

        // Y-handle tip
        var yTipProj = viewport.Scene.ProjectPointPerspective(centroid + new Vector3(0f, 65f, 0f));
        Assert.That(viewport.HitTestGizmo(new Point(yTipProj.X, yTipProj.Y)), Is.EqualTo(GizmoAxis.Y));

        // Away from any handle
        Assert.That(viewport.HitTestGizmo(new Point(10, 10)), Is.EqualTo(GizmoAxis.None));
    }

    [Test]
    public void HitTestGizmo_RotateMode_DetectsOrbitRings()
    {
        var viewport = new EngineViewport
        {
            Width = 800,
            Height = 600,
            Mode = TransformMode.Rotate
        };
        viewport.InitializeScene();

        var centroid = viewport.Scene!.Centroid;

        // Point on Ox ring (YZ-plane, 55f radius along Y)
        var oxPointProj = viewport.Scene.ProjectPointPerspective(centroid + new Vector3(0f, 55f, 0f));
        Assert.That(viewport.HitTestGizmo(new Point(oxPointProj.X, oxPointProj.Y)), Is.EqualTo(GizmoAxis.X));

        // Point on Oy ring (XZ-plane, 55f radius along X)
        var oyPointProj = viewport.Scene.ProjectPointPerspective(centroid + new Vector3(55f, 0f, 0f));
        Assert.That(viewport.HitTestGizmo(new Point(oyPointProj.X, oyPointProj.Y)), Is.EqualTo(GizmoAxis.Y));

        // Away from rings
        Assert.That(viewport.HitTestGizmo(new Point(10, 10)), Is.EqualTo(GizmoAxis.None));
    }

    [Test]
    public void ApplyAxisDrag_TranslateMode_LocksToSingleAxis()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Translate
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;

        // 1. Drag with locked X-axis
        viewport.ActiveAxis = GizmoAxis.X;
        viewport.ApplyMouseDrag(25f, -30f);

        Assert.That(viewport.Scene.Centroid.X, Is.GreaterThan(initialCentroid.X));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));

        // 2. Drag with locked Y-axis
        var afterX = viewport.Scene.Centroid;
        viewport.ActiveAxis = GizmoAxis.Y;
        viewport.ApplyMouseDrag(50f, 20f);

        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(afterX.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.LessThan(afterX.Y));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(afterX.Z).Within(Tolerance));

        // 3. Drag with locked Z-axis
        var afterY = viewport.Scene.Centroid;
        viewport.ActiveAxis = GizmoAxis.Z;
        viewport.ApplyMouseDrag(50f, -20f);

        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(afterY.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(afterY.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.GreaterThan(afterY.Z));
    }

    [Test]
    public void ApplyAxisDrag_RotateMode_RotatesAroundCentroid()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Rotate
        };
        viewport.InitializeScene(WireframeExample.House);

        var initialCentroid = viewport.Scene!.Centroid;

        // Drag X ring
        viewport.ActiveAxis = GizmoAxis.X;
        viewport.ApplyMouseDrag(0f, 20f);
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));

        // Drag Y ring
        viewport.ActiveAxis = GizmoAxis.Y;
        viewport.ApplyMouseDrag(20f, 0f);
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));

        // Drag Z ring
        viewport.ActiveAxis = GizmoAxis.Z;
        viewport.ApplyMouseDrag(20f, 0f);
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(Tolerance));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(Tolerance));
    }

    [Test]
    public void ApplyAxisDrag_ScaleMode_ScalesOnlyActiveAxis()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Scale
        };
        viewport.InitializeScene();

        var initialCentroid = viewport.Scene!.Centroid;

        // Lock X-axis and scale up
        viewport.ActiveAxis = GizmoAxis.X;
        viewport.ApplyMouseDrag(50f, 0f);

        // Centroid stays invariant during scaling
        Assert.That(viewport.Scene.Centroid.X, Is.EqualTo(initialCentroid.X).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Y, Is.EqualTo(initialCentroid.Y).Within(1e-3f));
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(initialCentroid.Z).Within(1e-3f));
    }

    [Test]
    public void ApplyAxisDrag_ScaleModeZ_ClampsAtMaxPupilGuardZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Scale
        };
        viewport.InitializeScene(WireframeExample.House);

        // Lock Z-axis and attempt massive scale up
        viewport.ActiveAxis = GizmoAxis.Z;
        viewport.ApplyMouseDrag(0f, -2500f);

        Assert.That(viewport.Scene!.GetMaxZ(), Is.LessThanOrEqualTo(WireframeScene.MaxPupilGuardZ + 1e-3f));
        Assert.That(viewport.Scene.GetMaxZ(), Is.EqualTo(WireframeScene.MaxPupilGuardZ).Within(1e-3f));
    }

    [Test]
    public void ApplyMouseDrag_ScaleMode_FreeDrag_ClampsAtMaxPupilGuardZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Scale
        };
        viewport.InitializeScene();

        // Free drag scale with huge magnitude
        viewport.ActiveAxis = GizmoAxis.None;
        viewport.ApplyMouseDrag(1500f, -1500f);

        Assert.That(viewport.Scene!.GetMaxZ(), Is.LessThanOrEqualTo(WireframeScene.MaxPupilGuardZ + 1e-3f));
        Assert.That(viewport.Scene.GetMaxZ(), Is.EqualTo(WireframeScene.MaxPupilGuardZ).Within(1e-3f));
    }

    [Test]
    public void SceneChanged_FiresOnTransformations()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400,
            Mode = TransformMode.Translate
        };
        viewport.InitializeScene();

        int eventCount = 0;
        viewport.SceneChanged += (_, _) => eventCount++;

        viewport.TranslateScene(5f, 5f, 0f);
        Assert.That(eventCount, Is.EqualTo(1));

        viewport.ApplyMouseDrag(10f, 10f);
        Assert.That(eventCount, Is.EqualTo(2));
    }

    [Test]
    public void TranslateScene_ZAxisClamping_PreventsCentroidExceedingMaxZ()
    {
        var viewport = new EngineViewport
        {
            Width = 400,
            Height = 400
        };
        viewport.InitializeScene(WireframeExample.House);

        // Initial centroid Z is around -318.18f
        Assert.That(viewport.Scene!.Centroid.Z, Is.EqualTo(-318.1818f).Within(1e-3f));

        // Attempt to move towards the screen by +1200f (-318.18 + 1200 = 881.82 > 700)
        viewport.TranslateScene(0f, 0f, 1200f);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(EngineViewport.MaxCentroidZ).Within(Tolerance));

        // Further attempts to move closer along +Z should be blocked
        viewport.TranslateScene(0f, 0f, 50f);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(EngineViewport.MaxCentroidZ).Within(Tolerance));

        // Moving back away from the screen (-Z) should always be permitted
        viewport.TranslateScene(0f, 0f, -50f);
        Assert.That(viewport.Scene.Centroid.Z, Is.EqualTo(EngineViewport.MaxCentroidZ - 50f).Within(Tolerance));
    }
}
