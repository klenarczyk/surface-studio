using System.Numerics;

namespace Core.Geometry;

public sealed class Vertex
{
    public float U { get; set; }
    public float V { get; set; }

    public VertexData Original { get; set; } = new();
    public VertexData Transformed { get; set; } = new();
}

public sealed class VertexData
{
    public Vector3 Position { get; set; }
    public Vector3 TangentU { get; set; }
    public Vector3 TangentV { get; set; }
    public Vector3 Normal { get; set; }
}