namespace graphics_engine;

/// <summary>
/// Represents an immutable 3-dimensional vector with single-precision floating point components.
/// </summary>
/// <param name="x">The initial X coordinate.</param>
/// <param name="y">The initial Y coordinate.</param>
/// <param name="z">The initial Z coordinate.</param>
public readonly struct Vector3(float x, float y, float z)
{
    /// <summary>
    /// The X coordinate of the vector.
    /// </summary>
    public readonly float X = x;

    /// <summary>
    /// The Y coordinate of the vector.
    /// </summary>
    public readonly float Y = y;

    /// <summary>
    /// The Z coordinate of the vector.
    /// </summary>
    public readonly float Z = z;
    
    /// <summary>
    /// Initializes a new instance of <see cref="Vector3"/> from a <see cref="Vector4"/> by discarding the W component.
    /// </summary>
    /// <param name="v">The 4D vector source.</param>
    public Vector3(Vector4 v) : this(v.X, v.Y, v.Z) { }

    /// <summary>
    /// Gets a vector with all components set to zero: (0, 0, 0).
    /// </summary>
    public static Vector3 Zero => new(0f, 0f, 0f); 
    
    /// <summary>
    /// Adds two vectors component-wise.
    /// </summary>
    public static Vector3 operator +(Vector3 a, Vector3 b) =>
        new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    /// <summary>
    /// Subtracts the second vector from the first vector component-wise.
    /// </summary>
    public static Vector3 operator -(Vector3 a, Vector3 b) =>
        new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    /// <summary>
    /// Negates each component of a vector.
    /// </summary>
    public static Vector3 operator -(Vector3 v) =>
        new(-v.X, -v.Y, -v.Z);

    /// <summary>
    /// Multiplies each component of a vector by a scalar value.
    /// </summary>
    public static Vector3 operator *(Vector3 v, float scalar) =>
        new(v.X * scalar, v.Y * scalar, v.Z * scalar);

    /// <summary>
    /// Multiplies each component of a vector by a scalar value.
    /// </summary>
    public static Vector3 operator *(float scalar, Vector3 v) => v * scalar;

    /// <summary>
    /// Returns a formatted string representation of the vector components with 4 decimal places.
    /// </summary>
    public override string ToString() => $"({X:F4}, {Y:F4}, {Z:F4})";
}
