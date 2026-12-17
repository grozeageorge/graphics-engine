namespace graphics_engine;

public static class LineClipper
{
    public static bool ClipSegment(Vector3 start, Vector3 end, out Vector3 clippedStart, out Vector3 clippedEnd)
    {
        // Case 1: start.Z <= 0 and end.Z <= 0
        if (start.Z <= 0 && end.Z <= 0)
        {
            clippedStart = start;
            clippedEnd = end;
            return true;
        }
        
        // Case 2: start.Z > 0 and end.Z <= 0
        if (start.Z > 0 && end.Z > 0)
        {
            clippedStart = default;
            clippedEnd = default;
            return false;
        }
        
        // Case 3: One endpoint behind (<= 0), one in front (> 0)
        var t = start.Z / (end.Z - start.Z);
        var c = new Vector3(
            start.X - t * (end.X - start.X),
            start.Y - t * (end.Y - start.Y),
            0f
        );

        if (start.Z <= 0)
        {
            // start is behind the screen: keep start, clip end to C
            clippedStart = start;
            clippedEnd = c;
        }
        else
        {
            // start is in front of the screen: clip start to C and keep end
            clippedStart = c;
            clippedEnd = end;
        }

        return true;
    
    }
}