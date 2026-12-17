namespace graphics_engine;

/// <summary>
/// Provides factory methods for generating standard 3D wireframe mesh models.
/// </summary>
public static class MeshFactory
{
    /// <summary>
    /// Generates a 3D wireframe cube centered at the specified coordinates with the given edge length.
    /// </summary>
    /// <param name="centerX">The X-coordinate of the cube's center.</param>
    /// <param name="centerY">The Y-coordinate of the cube's center.</param>
    /// <param name="centerZ">The Z-coordinate of the cube's center in world space (typically negative, behind the screen plane).</param>
    /// <param name="size">The edge length of the cube.</param>
    /// <returns>
    /// A tuple containing:
    /// <list type="bullet">
    ///   <item><description><c>Vertices</c>: 8 distinct <see cref="Vector3"/> corner vertices.</description></item>
    ///   <item><description><c>Edges</c>: 12 index pairs defining the wireframe edges of the cube.</description></item>
    /// </list>
    /// </returns>
    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateCube(
        float centerX,
        float centerY,
        float centerZ,
        float size)
    {
        var half = size / 2f;
        var minX = centerX - half;
        var maxX = centerX + half;
        var minY = centerY - half;
        var maxY = centerY + half;
        var minZ = centerZ - half;
        var maxZ = centerZ + half;

        var vertices = new List<Vector3>(8)
        {
            // Front face (minZ)
            new(minX, minY, minZ), // 0
            new(maxX, minY, minZ), // 1
            new(maxX, maxY, minZ), // 2
            new(minX, maxY, minZ), // 3

            // Back face (maxZ)
            new(minX, minY, maxZ), // 4
            new(maxX, minY, maxZ), // 5
            new(maxX, maxY, maxZ), // 6
            new(minX, maxY, maxZ), // 7
        };

        var edges = new List<(int StartIndex, int EndIndex)>(12)
        {
            // Front face loop
            (0, 1),
            (1, 2),
            (2, 3),
            (3, 0),

            // Back face loop
            (4, 5),
            (5, 6),
            (6, 7),
            (7, 4),

            // Connecting edges between front and back faces
            (0, 4),
            (1, 5),
            (2, 6),
            (3, 7),
        };

        return (vertices, edges);
    }

    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateHouse(float centerX,
        float centerY, float centerZ, float width, float height, float depth)
    {
        // 1. Main box (walls)

        var wallVertices = new List<Vector3>(8)
        {
            new(centerX - width / 2, centerY - height / 2, centerZ - depth / 2), // 0 Back bottom left
            new(centerX + width / 2, centerY - height / 2, centerZ - depth / 2), // 1 Back bottom right
            new(centerX + width / 2, centerY + height / 2, centerZ - depth / 2), // 2 Back top right
            new(centerX - width / 2, centerY + height / 2, centerZ - depth / 2), // 3 Back top left
            new(centerX - width / 2, centerY - height / 2, centerZ + depth / 2), // 4 Front bottom left
            new(centerX + width / 2, centerY - height / 2, centerZ + depth / 2), // 5 Front bottom right
            new(centerX + width / 2, centerY + height / 2, centerZ + depth / 2), // 6 Front top right
            new(centerX - width / 2, centerY + height / 2, centerZ + depth / 2), // 7 Front top left
        };

        var wallEdges = new List<(int StartIndex, int EndIndex)>(12)
        {
            (0, 1), (1, 2), (2, 3), (3, 0), // Back face
            (4, 5), (5, 6), (6, 7), (7, 4), // Front face
            (0, 4), (1, 5), (2, 6), (3, 7) // Connecting edges
        };

        // 2. Roof (triangular prism)

        var roofHeight = height / 2; // Height of the roof above the main box
        var roofVertices = new List<Vector3>(2)
        {
            new(centerX, centerY + height / 2 + roofHeight, centerZ - depth / 2), // 8: Roof back peak
            new(centerX, centerY + height / 2 + roofHeight, centerZ + depth / 2) // 9: Roof front peak
        };

        var roofEdges = new List<(int StartIndex, int EndIndex)>(5)
        {
            (2, 8), (3, 8), (6, 9), (7, 9), (8, 9) // Roof peak connections
        };

        // 3. Door (rectangle on front face)

        var doorWidth = width / 4;
        var doorHeight = height / 2;
        var doorVertices = new List<Vector3>(4)
        {
            new(centerX - doorWidth / 2, centerY - height / 2, centerZ + depth / 2), // 10: Bottom left
            new(centerX + doorWidth / 2, centerY - height / 2, centerZ + depth / 2), // 11: Bottom right
            new(centerX + doorWidth / 2, centerY - height / 2 + doorHeight, centerZ + depth / 2), // 12: Top right
            new(centerX - doorWidth / 2, centerY - height / 2 + doorHeight, centerZ + depth / 2) // 13: Top left
        };

        var doorEdges = new List<(int StartIndex, int EndIndex)>(4)
        {
            (10, 11), (11, 12), (12, 13), (13, 10) // Door rectangle
        };

        // 4. Two windows (rectangles on front face)

        var windowWidth = width / 5;
        var windowHeight = height / 4;

        var windowsVertices = new List<Vector3>(8)
        {
            // Left window
            new(centerX - width / 2 + windowWidth, centerY + windowHeight / 4, centerZ + depth / 2), // 14: Bottom left
            new(centerX - width / 2 + 2 * windowWidth, centerY + windowHeight / 4,
                centerZ + depth / 2), // 15: Bottom right
            new(centerX - width / 2 + 2 * windowWidth, centerY + windowHeight, centerZ + depth / 2), // 16: Top right
            new(centerX - width / 2 + windowWidth, centerY + windowHeight, centerZ + depth / 2), // 17: Top left

            // Right window
            new(centerX + width / 2 - 2 * windowWidth, centerY + windowHeight / 4,
                centerZ + depth / 2), // 18: Bottom left
            new(centerX + width / 2 - windowWidth, centerY + windowHeight / 4, centerZ + depth / 2), // 19: Bottom right
            new(centerX + width / 2 - windowWidth, centerY + windowHeight, centerZ + depth / 2), // 20: Top right
            new(centerX + width / 2 - 2 * windowWidth, centerY + windowHeight, centerZ + depth / 2) // 21: Top left
        };

        var windowsEdges = new List<(int StartIndex, int EndIndex)>(8)
        {
            // Left window
            (14, 15), (15, 16), (16, 17), (17, 14),
            // Right window
            (18, 19), (19, 20), (20, 21), (21, 18)
        };

        // Combine all vertices and edges into single lists

        var allVertices = new List<Vector3>();
        allVertices.AddRange(wallVertices); // 0-7
        allVertices.AddRange(roofVertices); // 8-9
        allVertices.AddRange(doorVertices); // 10-13
        allVertices.AddRange(windowsVertices); // 14-21

        var allEdges = new List<(int StartIndex, int EndIndex)>();
        allEdges.AddRange(wallEdges);
        allEdges.AddRange(roofEdges);
        allEdges.AddRange(doorEdges);
        allEdges.AddRange(windowsEdges);

        return (allVertices, allEdges);
    }

    private static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateParametricCurve(
        Func<float, Vector3> curveEvaluator, float tMin, float tMax, int numSegments)
    {
        if (numSegments < 1)
        {
            throw new ArgumentException("Number of segments must be at least 1.", nameof(numSegments));
        }

        var vertices = new List<Vector3>(numSegments + 1);
        var edges = new List<(int StartIndex, int EndIndex)>(numSegments);

        var deltaT = (tMax - tMin) / numSegments;

        for (var i = 0; i <= numSegments; i++)
        {
            var t = tMin + i * deltaT;
            vertices.Add(curveEvaluator(t));

            if (i > 0)
            {
                edges.Add((i - 1, i));
            }

        }

        return (vertices, edges);
    }

    private static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateParametricSurface(
        Func<float, float, Vector3> surfaceEvaluator, float uMin, float uMax, float vMin, float vMax, int m, int n)
    {
        if (m < 1 || n < 1)
        {
            throw new ArgumentException("Number of segments must be at least 1.");
        }

        var vertices = new List<Vector3>((m + 1) * (n + 1));
        var edges = new List<(int StartIndex, int EndIndex)>(m * n * 2 + m + n);

        var deltaU = (uMax - uMin) / m;
        var deltaV = (vMax - vMin) / n;

        for (var i = 0; i <= m; i++)
        {
            var u = uMin + i * deltaU;
            for (var j = 0; j <= n; j++)
            {
                var v = vMin + j * deltaV;
                vertices.Add(surfaceEvaluator(u, v));
            }
        }

        // 1. Parallels
        for (var i = 0; i <= m; i++)
        {
            for (var j = 0; j < n; j++)
            {
                var startIndex = i * (n + 1) + j;
                var endIndex = i * (n + 1) + (j + 1);
                edges.Add((startIndex, endIndex));
            }
        }

        // 2. Meridians
        for (var i = 0; i < m; i++)
        {
            for (var j = 0; j <= n; j++)
            {
                var startIndex = i * (n + 1) + j;
                var endIndex = (i + 1) * (n + 1) + j;
                edges.Add((startIndex, endIndex));
            }
        }

        return (vertices, edges);
    }

    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateHelix(
        float r = 100f,
        float alpha = 10f,
        float H = 250f,
        float uMin = -20f,
        float uMax = 20f,
        int numSegments = 100
    )
    {
        return CreateParametricCurve(
            u => new Vector3(
                r * MathF.Cos(u),
                alpha * u,
                r * MathF.Sin(u) - H
            ),
            uMin,
            uMax,
            numSegments
        );
    }

    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateSpiral(
        float r = 10f,
        float alpha = 10f,
        float H = 500f,
        float uMin = 0f,
        float uMax = 40f,
        int numSegments = 200
    )
    {
        return CreateParametricCurve(
            u => new Vector3(
                r * u * MathF.Cos(u),
                alpha * u - 200f,
                r * u * MathF.Sin(u) - H
            ),
            uMin,
            uMax,
            numSegments
        );
    }

    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateEllipsoid(
        float a = 200f,
        float b = 300f,
        float c = 400f,
        float uMin = -MathF.PI / 2f,
        float uMax = MathF.PI / 2f,
        float vMin = 0f,
        float vMax = 2 * MathF.PI,
        int m = 50,
        int n = 50,
        int h = 500
    )
    {
        return CreateParametricSurface(
            (u, v) => new Vector3(
                a * MathF.Cos(u) * MathF.Cos(v),
                b * MathF.Sin(u),
                c * MathF.Cos(u) * MathF.Sin(v) - h
            ),
            uMin,
            uMax,
            vMin,
            vMax,
            m,
            n
        );

    }

    public static (List<Vector3> Vertices, List<(int StartIndex, int EndIndex)> Edges) CreateSaddle(
        float alpha = 10f,
        float beta = 50f,
        float h = 100f,
        float uMin = -20f,
        float uMax = 20f,
        float vMin = -20f,
        float vMax = 20f,
        int m = 50,
        int n = 50
    )
    {
        return CreateParametricSurface(
            (u, v) => new Vector3(
                alpha * u,
                beta * MathF.Cos(u) * MathF.Cos(v),
                alpha * v - h
            ),
            uMin,
            uMax,
            vMin,
            vMax,
            m,
            n
        );
    }
}
