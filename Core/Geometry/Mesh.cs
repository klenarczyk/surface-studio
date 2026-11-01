namespace Core.Geometry;

public sealed class Mesh
{
    public List<Triangle> Triangles { get; } = [];
    
    public int TriangleCount => Triangles.Count;
}