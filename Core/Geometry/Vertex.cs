using System.Numerics;

namespace Core.Geometry;

public sealed class Vertex
{
    public float U { get; }
    public float V { get; }

    public VertexData Original { get; }
    public VertexData Transformed { get; set; }

    public Vertex(BezierSurface surface, float u, float v)
    {
        U = u;
        V = v;

        var position = surface.Evaluate(u, v);
        var tangentU = surface.EvaluateTangentU(u, v);
        var tangentV = surface.EvaluateTangentV(u, v);
        var normal = surface.EvaluateNormal(u, v);

        Original = new VertexData(position, tangentU, tangentV, normal);
        Transformed = Original;
    }
}

public readonly record struct VertexData(
    Vector3 Position, 
    Vector3 TangentU, 
    Vector3 TangentV, 
    Vector3 Normal
);