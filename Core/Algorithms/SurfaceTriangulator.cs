using Core.Geometry;

namespace Core.Algorithms;

public static class SurfaceTriangulator
{
    public static Mesh Triangulate(BezierSurface surface, int resolution)
    {
        if (resolution < 1)
            throw new ArgumentOutOfRangeException(nameof(resolution), "Resolution must be at least 1.");
        
        var vertices = new Vertex[resolution + 1, resolution + 1];

        for (var i = 0; i <= resolution; i++)
        {
            float u = (float)i / resolution;

            for (var j = 0; j <= resolution; j++)
            {
                float v = (float)j / resolution;

                vertices[i, j] = new Vertex(surface, u, v);
            }
        }

        var triangles = new List<Triangle>(resolution * resolution * 2);
        
        for (var i = 0; i < resolution; i++)
        for (var j = 0; j < resolution; j++)
        {
            var v00 = vertices[i, j];
            var v10 = vertices[i + 1, j];
            var v01 = vertices[i, j + 1];
            var v11 = vertices[i + 1, j + 1];
            
            triangles.Add(new Triangle(v00, v10, v01));
            triangles.Add(new Triangle(v10, v11, v01));
        }

        return new Mesh(triangles);
    }
}