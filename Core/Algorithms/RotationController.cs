using System.Numerics;
using Core.Geometry;
using Core.Model;

namespace Core.Algorithms;

public static class RotationController
{
    public static void Rotate(Scene scene, float deltaX, float deltaY)
    {
        var aroundX = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -deltaY);
        var aroundY = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -deltaX);
        
        scene.Rotation = Quaternion.Normalize(
            aroundX * aroundY * scene.Rotation
        );

        UpdateTransformedVertices(scene);
    }

    public static void UpdateTransformedVertices(Scene scene)
    {
        var vertices = GetUniqueVertices(scene);

        if (vertices.Count == 0)
            return;
        
        foreach (var vertex in vertices)
        {
            var original = vertex.Original;

            var position = Vector3.Transform(original.Position, scene.Rotation);
            var tangentU = Vector3.Transform(original.TangentU, scene.Rotation);
            var tangentV = Vector3.Transform(original.TangentV, scene.Rotation);
            var normal = Vector3.Transform(original.Normal, scene.Rotation);
            
            if (normal.LengthSquared() > 1e-6)
                normal = Vector3.Normalize(normal);

            vertex.Transformed = new VertexData(position, tangentU, tangentV, normal);
        }
    }
    
    private static List<Vertex> GetUniqueVertices(Scene scene)
    {
        HashSet<Vertex> vertices = [];

        foreach (var triangle in scene.Surfaces.SelectMany(surface => surface.Mesh.Triangles))
        {
            vertices.Add(triangle.A);
            vertices.Add(triangle.B);
            vertices.Add(triangle.C);
        }

        return [.. vertices];
    }
}