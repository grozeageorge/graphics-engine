namespace graphics_engine.Tests;

[TestFixture]
public class LineClipperTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public void ClipSegment_BothEndpointsBehindScreen_KeepsSegment()
    {
        var start = new Vector3(1f, 2f, -10f);
        var end = new Vector3(5f, 6f, 0f);

        var isVisible = LineClipper.ClipSegment(start, end, out var clippedStart, out var clippedEnd);

        Assert.That(isVisible, Is.True);
        Assert.That(clippedStart, Is.EqualTo(start));
        Assert.That(clippedEnd, Is.EqualTo(end));
    }

    [Test]
    public void ClipSegment_BothEndpointsInFrontOfScreen_RejectsSegment()
    {
        var isVisible = LineClipper.ClipSegment(
            new Vector3(1f, 2f, 10f),
            new Vector3(5f, 6f, 20f),
            out var clippedStart,
            out var clippedEnd);

        Assert.That(isVisible, Is.False);
        Assert.That(clippedStart, Is.EqualTo(default(Vector3)));
        Assert.That(clippedEnd, Is.EqualTo(default(Vector3)));
    }

    [Test]
    public void ClipSegment_CrossingScreenPlane_ClipsAtZZeroAndPreservesEndpointOrder()
    {
        var start = new Vector3(2f, 4f, 10f);
        var end = new Vector3(8f, 12f, -10f);

        var isVisible = LineClipper.ClipSegment(start, end, out var clippedStart, out var clippedEnd);

        Assert.That(isVisible, Is.True);
        Assert.That(clippedStart.X, Is.EqualTo(5f).Within(Tolerance));
        Assert.That(clippedStart.Y, Is.EqualTo(8f).Within(Tolerance));
        Assert.That(clippedStart.Z, Is.EqualTo(0f).Within(Tolerance));
        Assert.That(clippedEnd, Is.EqualTo(end));
    }
}