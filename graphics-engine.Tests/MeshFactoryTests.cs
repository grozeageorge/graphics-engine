namespace graphics_engine.Tests;

[TestFixture]
public class MeshFactoryTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public void CreateCube_ReturnsEightDistinctVerticesAndTwelveEdges()
    {
        float cx = 100f;
        float cy = 200f;
        float cz = -400f;
        float size = 180f;

        var (vertices, edges) = MeshFactory.CreateCube(cx, cy, cz, size);

        // 1. Assert exactly 8 vertices and 12 edges
        Assert.That(vertices.Count, Is.EqualTo(8));
        Assert.That(edges.Count, Is.EqualTo(12));

        // 2. Assert all 8 vertices are distinct
        var distinctCount = vertices.Distinct().Count();
        Assert.That(distinctCount, Is.EqualTo(8));

        // 3. Assert centroid matches (cx, cy, cz)
        var sumX = vertices.Sum(v => v.X);
        var sumY = vertices.Sum(v => v.Y);
        var sumZ = vertices.Sum(v => v.Z);

        Assert.That(sumX / 8f, Is.EqualTo(cx).Within(Tolerance));
        Assert.That(sumY / 8f, Is.EqualTo(cy).Within(Tolerance));
        Assert.That(sumZ / 8f, Is.EqualTo(cz).Within(Tolerance));

        // 4. Assert edge valid index ranges and non-degeneracy
        foreach (var (start, end) in edges)
        {
            Assert.That(start, Is.InRange(0, 7));
            Assert.That(end, Is.InRange(0, 7));
            Assert.That(start, Is.Not.EqualTo(end));
        }

        // 5. Assert bounding box extents
        float half = size / 2f;
        Assert.That(vertices.Min(v => v.X), Is.EqualTo(cx - half).Within(Tolerance));
        Assert.That(vertices.Max(v => v.X), Is.EqualTo(cx + half).Within(Tolerance));
        Assert.That(vertices.Min(v => v.Y), Is.EqualTo(cy - half).Within(Tolerance));
        Assert.That(vertices.Max(v => v.Y), Is.EqualTo(cy + half).Within(Tolerance));
        Assert.That(vertices.Min(v => v.Z), Is.EqualTo(cz - half).Within(Tolerance));
        Assert.That(vertices.Max(v => v.Z), Is.EqualTo(cz + half).Within(Tolerance));
    }

    [Test]
    public void CreateHouse_ReturnsHardCodedWireframeWithValidEdges()
    {
        var (vertices, edges) = MeshFactory.CreateHouse(400f, 300f, -400f, 180f, 160f, 300f);

        Assert.That(vertices.Count, Is.EqualTo(22));
        Assert.That(edges.Count, Is.EqualTo(29));
        Assert.That(vertices.Distinct().Count(), Is.EqualTo(vertices.Count));

        foreach (var (start, end) in edges)
        {
            Assert.That(start, Is.InRange(0, vertices.Count - 1));
            Assert.That(end, Is.InRange(0, vertices.Count - 1));
            Assert.That(start, Is.Not.EqualTo(end));
        }
    }

    [Test]
    public void CreateParametricExamples_UseCourseFourEquationsAndSampling()
    {
        var (helixVertices, helixEdges) = MeshFactory.CreateHelix();
        Assert.That(helixVertices.Count, Is.EqualTo(101));
        Assert.That(helixEdges.Count, Is.EqualTo(100));
        Assert.That(helixVertices[0].X, Is.EqualTo(100f * MathF.Cos(-20f)).Within(Tolerance));
        Assert.That(helixVertices[0].Y, Is.EqualTo(-200f).Within(Tolerance));
        Assert.That(helixVertices[0].Z, Is.EqualTo(100f * MathF.Sin(-20f) - 250f).Within(Tolerance));

        var (spiralVertices, spiralEdges) = MeshFactory.CreateSpiral();
        Assert.That(spiralVertices.Count, Is.EqualTo(201));
        Assert.That(spiralEdges.Count, Is.EqualTo(200));
        Assert.That(spiralVertices[0], Is.EqualTo(new Vector3(0f, -200f, -500f)));

        var (ellipsoidVertices, ellipsoidEdges) = MeshFactory.CreateEllipsoid();
        Assert.That(ellipsoidVertices.Count, Is.EqualTo(2601));
        Assert.That(ellipsoidEdges.Count, Is.EqualTo(5100));
        Assert.That(ellipsoidVertices[25 * 51], Is.EqualTo(new Vector3(200f, 0f, -500f)));

        var (saddleVertices, saddleEdges) = MeshFactory.CreateSaddle();
        Assert.That(saddleVertices.Count, Is.EqualTo(2601));
        Assert.That(saddleEdges.Count, Is.EqualTo(5100));
        Assert.That(saddleVertices[0].X, Is.EqualTo(-200f).Within(Tolerance));
        Assert.That(saddleVertices[0].Y, Is.EqualTo(50f * MathF.Cos(-20f) * MathF.Cos(-20f)).Within(Tolerance));
        Assert.That(saddleVertices[0].Z, Is.EqualTo(-300f).Within(Tolerance));
    }
}
