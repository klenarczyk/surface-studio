namespace Core.Geometry;

public class Mesh(List<Triangle> triangles)
{
    public IReadOnlyList<Triangle> Triangles { get; } = triangles;
    public int TriangleCount => Triangles.Count;
}