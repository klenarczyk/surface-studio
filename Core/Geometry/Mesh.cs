namespace Core.Geometry;

public sealed class Mesh(List<Triangle> triangles)
{
    public IReadOnlyList<Triangle> Triangles { get; } = triangles;
    public int TriangleCount => Triangles.Count;
}