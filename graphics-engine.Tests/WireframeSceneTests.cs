namespace graphics_engine.Tests;

[TestFixture]
public class WireframeSceneTests
{
    private const float Tolerance = 1e-4f;
    
    [Test]
    public void Constructor_InitializesAllParameters()
    {
        var vertices = new List<Vector3> { new(50f, 50f, -200f), new(0f, 0f, 0f) };
        var edges = new List<(int, int)> { new(0, 1) };
        
        var scene = new WireframeScene(100f, 100f, vertices, edges);
        
        Assert.That(scene.Edges, Is.EqualTo(edges));

        var projected = scene.ProjectScenePerspective();
        
        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(50f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(50f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void ProjectPointPerspective_ProjectsCorrectly()
    {
        var vertices = new List<Vector3> { new(50f, 50f, -200f), new(0f, 0f, 0f) };
        var edges = new List<(int, int)> { new(0, 1) };
        
        var scene = new WireframeScene(200f, 200f, vertices, edges);
        var point = new Vector3(100f, 100f, -400f);
        
        var projected = scene.ProjectPointPerspective(point);
        
        Assert.That(projected.X, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected.Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected.Z, Is.EqualTo(0f).Within(Tolerance));
    }

    [Test]
    public void ProjectScenePerspective_ProjectsAllVertices()
    {
        var vertices = new List<Vector3> { new(100f, 100f, -400f), new(0f, 0f, 0f) };
        var edges = new List<(int, int)> { new(0, 1) };
        
        var scene = new WireframeScene(200f, 200f, vertices, edges);
        
        var projected = scene.ProjectScenePerspective();
        
        Assert.That(projected.Count, Is.EqualTo(vertices.Count));
        Assert.That(projected[0].X, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));
    }
    
    [Test]
    public void ProjectScenePerspective_EmptyVertices_ReturnsEmptyList()
    {
        var vertices = new List<Vector3>();
        var edges = new List<(int, int)>();
        
        var scene = new WireframeScene(200f, 200f, vertices, edges);
        
        var projected = scene.ProjectScenePerspective();
        
        Assert.That(projected.Count, Is.EqualTo(0));
    }
    
    [Test]
    public void ProjectScenePerspective_TransformedVertices_ProjectCorrectly()
    {
        var vertices = new List<Vector3> { new(100f, 100f, -400f), new(0f, 0f, 0f) };
        var edges = new List<(int, int)> { new(0, 1) };
        
        var scene = new WireframeScene(200f, 200f, vertices, edges);
        
        // Apply a translation transformation to the scene: (100, 100, -400) -> (150, 150, -400)
        scene.Translate(50f, 50f, 0f);
        
        var projected = scene.ProjectScenePerspective();
        
        Assert.That(projected.Count, Is.EqualTo(vertices.Count));
        // Viewer pupil: (100, 100, 800)
        // depthRatio = 800 / (-400 - 800) = -2/3
        // xProjected = 100 - (-2/3) * (150 - 100) = 400/3 (~133.3333f)
        // yProjected = 100 + (-2/3) * (150 - 100) = 200/3 (~66.6667f)
        Assert.That(projected[0].X, Is.EqualTo(400f / 3f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(200f / 3f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));
    }

    #region Centroid Hook Tests

    [Test]
    public void Centroid_ReturnsAccurateCenterOfGravity()
    {
        var vertices = new List<Vector3>
        {
            new(50f, 100f, -300f),
            new(150f, 100f, -300f),
            new(100f, 50f, -300f),
            new(100f, 150f, -300f)
        };
        var edges = new List<(int, int)> { (0, 1), (2, 3) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        // Initial centroid = (100, 100, -300)
        Assert.That(scene.Centroid.X, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(scene.Centroid.Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(scene.Centroid.Z, Is.EqualTo(-300f).Within(Tolerance));

        // After translate (10, -20, 30) -> centroid becomes (110, 80, -270)
        scene.Translate(10f, -20f, 30f);
        Assert.That(scene.Centroid.X, Is.EqualTo(110f).Within(Tolerance));
        Assert.That(scene.Centroid.Y, Is.EqualTo(80f).Within(Tolerance));
        Assert.That(scene.Centroid.Z, Is.EqualTo(-270f).Within(Tolerance));

        // After centroid-based rotation and scaling, centroid remains invariant
        scene.RotateOz(45f);
        scene.RotateOx(30f);
        scene.RotateOy(60f);
        scene.Scale(2f, 0.5f, 1.5f);

        Assert.That(scene.Centroid.X, Is.EqualTo(110f).Within(Tolerance));
        Assert.That(scene.Centroid.Y, Is.EqualTo(80f).Within(Tolerance));
        Assert.That(scene.Centroid.Z, Is.EqualTo(-270f).Within(Tolerance));
    }

    [Test]
    public void Centroid_EmptyVertices_ReturnsVector3Zero()
    {
        var scene = new WireframeScene(200f, 200f, new List<Vector3>(), new List<(int, int)>());
        Assert.That(scene.Centroid, Is.EqualTo(Vector3.Zero));
    }

    #endregion

    #region Centroid-Based Rotation Tests

    [Test]
    public void RotateOz_RotatesAroundCentroid_DoesNotOrbitWorldOrigin()
    {
        // Define a vertical segment centered at (100, 100, -400), away from world origin (0, 0, 0)
        var vertices = new List<Vector3>
        {
            new(100f, 60f, -400f),
            new(100f, 140f, -400f)
        };
        var edges = new List<(int, int)> { (0, 1) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        scene.RotateOz(90f);

        var projected = scene.ProjectScenePerspective();

        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(380f / 3f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));

        Assert.That(projected[1].X, Is.EqualTo(220f / 3f).Within(Tolerance));
        Assert.That(projected[1].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[1].Z, Is.EqualTo(0f).Within(Tolerance));

        var centroidX = (projected[0].X + projected[1].X) / 2f;
        var centroidY = (projected[0].Y + projected[1].Y) / 2f;
        Assert.That(centroidX, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(centroidY, Is.EqualTo(100f).Within(Tolerance));
    }

    [Test]
    public void RotateOx_RotatesAroundCentroid_DoesNotOrbitWorldOrigin()
    {
        var vertices = new List<Vector3>
        {
            new(100f, 140f, -400f),
            new(100f, 60f, -400f)
        };
        var edges = new List<(int, int)> { (0, 1) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        scene.RotateOx(180f);

        var projected = scene.ProjectScenePerspective();

        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(380f / 3f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));

        Assert.That(projected[1].X, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[1].Y, Is.EqualTo(220f / 3f).Within(Tolerance));
        Assert.That(projected[1].Z, Is.EqualTo(0f).Within(Tolerance));

        var centroidY = (projected[0].Y + projected[1].Y) / 2f;
        Assert.That(centroidY, Is.EqualTo(100f).Within(Tolerance));
    }

    [Test]
    public void RotateOy_RotatesAroundCentroid_DoesNotOrbitWorldOrigin()
    {
        var vertices = new List<Vector3>
        {
            new(140f, 100f, -400f),
            new(60f, 100f, -400f)
        };
        var edges = new List<(int, int)> { (0, 1) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        scene.RotateOy(180f);

        var projected = scene.ProjectScenePerspective();

        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(220f / 3f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));

        Assert.That(projected[1].X, Is.EqualTo(380f / 3f).Within(Tolerance));
        Assert.That(projected[1].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[1].Z, Is.EqualTo(0f).Within(Tolerance));

        var centroidX = (projected[0].X + projected[1].X) / 2f;
        Assert.That(centroidX, Is.EqualTo(100f).Within(Tolerance));
    }

    #endregion

    #region Centroid-Based Scaling Tests

    [Test]
    public void Scale_Uniform_ScalesRelativeToCentroid()
    {
        var vertices = new List<Vector3>
        {
            new(80f, 100f, -400f),
            new(120f, 100f, -400f)
        };
        var edges = new List<(int, int)> { (0, 1) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        scene.Scale(2f, 2f, 2f);

        var projected = scene.ProjectScenePerspective();

        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(220f / 3f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));

        Assert.That(projected[1].X, Is.EqualTo(380f / 3f).Within(Tolerance));
        Assert.That(projected[1].Y, Is.EqualTo(100f).Within(Tolerance));
        Assert.That(projected[1].Z, Is.EqualTo(0f).Within(Tolerance));

        var centroidX = (projected[0].X + projected[1].X) / 2f;
        Assert.That(centroidX, Is.EqualTo(100f).Within(Tolerance));
    }

    [Test]
    public void Scale_NonUniform_ScalesCoordinatesIndependentlyRelativeToCentroid()
    {
        var vertices = new List<Vector3>
        {
            new(90f, 80f, -400f),
            new(110f, 120f, -400f)
        };
        var edges = new List<(int, int)> { (0, 1) };
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        scene.Scale(3f, 0.5f, 1f);

        var projected = scene.ProjectScenePerspective();

        Assert.That(projected.Count, Is.EqualTo(2));
        Assert.That(projected[0].X, Is.EqualTo(80f).Within(Tolerance));
        Assert.That(projected[0].Y, Is.EqualTo(320f / 3f).Within(Tolerance));
        Assert.That(projected[0].Z, Is.EqualTo(0f).Within(Tolerance));

        Assert.That(projected[1].X, Is.EqualTo(120f).Within(Tolerance));
        Assert.That(projected[1].Y, Is.EqualTo(280f / 3f).Within(Tolerance));
        Assert.That(projected[1].Z, Is.EqualTo(0f).Within(Tolerance));

        var centroidX = (projected[0].X + projected[1].X) / 2f;
        Assert.That(centroidX, Is.EqualTo(100f).Within(Tolerance));
    }

    [Test]
    public void Scale_Uniform_ClampsMaxZAtMaxPupilGuardZ()
    {
        var (vertices, edges) = MeshFactory.CreateCube(100f, 100f, -400f, 180f);
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        // Initial cube: centroid Z = -400, front face Z = -310
        Assert.That(scene.GetMaxZ(), Is.EqualTo(-310f).Within(Tolerance));

        // Huge scale attempt (20x) would push front face to -400 + 20 * 90 = +1400 > 750
        scene.Scale(20f, 20f, 20f);

        // Front face must be clamped strictly to MaxPupilGuardZ (750f)
        Assert.That(scene.GetMaxZ(), Is.LessThanOrEqualTo(WireframeScene.MaxPupilGuardZ + 1e-3f));
        Assert.That(scene.GetMaxZ(), Is.EqualTo(WireframeScene.MaxPupilGuardZ).Within(1e-3f));
        Assert.That(scene.Centroid.Z, Is.EqualTo(-400f).Within(Tolerance));
    }

    [Test]
    public void Scale_AxisZ_ClampsMaxZAtMaxPupilGuardZ()
    {
        var (vertices, edges) = MeshFactory.CreateCube(100f, 100f, -400f, 180f);
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        // Scale along Z only with a large factor
        scene.Scale(1f, 1f, 15f);

        Assert.That(scene.GetMaxZ(), Is.LessThanOrEqualTo(WireframeScene.MaxPupilGuardZ + 1e-3f));
        Assert.That(scene.GetMaxZ(), Is.EqualTo(WireframeScene.MaxPupilGuardZ).Within(1e-3f));
    }

    [Test]
    public void Scale_NegativeOrZero_IsRejected()
    {
        var (vertices, edges) = MeshFactory.CreateCube(100f, 100f, -400f, 180f);
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        var initialMaxZ = scene.GetMaxZ();

        scene.Scale(-2f, 1f, 1f);
        Assert.That(scene.GetMaxZ(), Is.EqualTo(initialMaxZ).Within(Tolerance));

        scene.Scale(1f, 1f, 0f);
        Assert.That(scene.GetMaxZ(), Is.EqualTo(initialMaxZ).Within(Tolerance));
    }

    [Test]
    public void GetMaxZ_And_GetMinZ_ReturnAccurateExtents()
    {
        var (vertices, edges) = MeshFactory.CreateCube(100f, 100f, -400f, 100f);
        var scene = new WireframeScene(200f, 200f, vertices, edges);

        // Half-size = 50, centroid Z = -400
        Assert.That(scene.GetMaxZ(), Is.EqualTo(-350f).Within(Tolerance));
        Assert.That(scene.GetMinZ(), Is.EqualTo(-450f).Within(Tolerance));
        Assert.That(scene.MaxZ, Is.EqualTo(-350f).Within(Tolerance));
    }

    #endregion

    #region Edge Handling Tests

    [Test]
    public void Edges_ReturnsExactIndexPairsPassedToConstructor()
    {
        var vertices = new List<Vector3>
        {
            new(0f, 0f, -100f),
            new(10f, 0f, -100f),
            new(10f, 10f, -100f),
            new(0f, 10f, -100f)
        };
        var expectedEdges = new List<(int, int)>
        {
            (0, 1),
            (1, 2),
            (2, 3),
            (3, 0),
            (0, 2)
        };

        var scene = new WireframeScene(200f, 200f, vertices, expectedEdges);

        Assert.That(scene.Edges, Is.EqualTo(expectedEdges));
        Assert.That(scene.Edges.Count, Is.EqualTo(5));
        for (int i = 0; i < expectedEdges.Count; i++)
        {
            Assert.That(scene.Edges[i].StartIndex, Is.EqualTo(expectedEdges[i].Item1));
            Assert.That(scene.Edges[i].EndIndex, Is.EqualTo(expectedEdges[i].Item2));
        }
    }

    [Test]
    public void Edges_EmptyList_ReturnsEmptyEdges()
    {
        var vertices = new List<Vector3> { new(10f, 10f, -100f) };
        var emptyEdges = new List<(int, int)>();

        var scene = new WireframeScene(200f, 200f, vertices, emptyEdges);

        Assert.That(scene.Edges, Is.Empty);
    }

    #endregion
}
