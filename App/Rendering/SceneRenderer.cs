using System;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Media;
using Core.Geometry;
using Core.Model;

namespace App.Rendering;

public class SceneRenderer : IDisposable
{
    private static readonly Color BackgroundColor = Color.Parse("#F0F2F5");
    
    private FrameBuffer? _frameBuffer;
    private ZBuffer? _zBuffer;
    private TriangleRasterizer? _rasterizer;
    
    public void Draw(DrawingContext context, Rect bounds)
        => _frameBuffer?.Draw(context, bounds);

    public void Render(Scene scene, int width, int height)
    {
        if (width <= 0 || height <= 0)
            return;
        
        EnsureBuffers(width, height);

        _frameBuffer!.Clear(BackgroundColor);
        _zBuffer!.Clear();

        var vertices = scene.Surfaces
            .SelectMany(s => s.Mesh.Triangles)
            .SelectMany(t => new[] { t.A, t.B, t.C })
            .Distinct()
            .ToList();

        if (vertices.Count == 0)
        {
            _frameBuffer.CopyPixelsToBitmap();
            return;
        }

        var min = vertices[0].Original.Position;
        var max = min;

        foreach (var vertex in vertices)
        {
            min = Vector3.Min(min, vertex.Original.Position);
            max = Vector3.Max(max, vertex.Original.Position);
        }

        var center = (min + max) / 2f;
        float radius = (max - min).Length() / 2f;

        if (radius < 1e-4)
        {
            _frameBuffer.CopyPixelsToBitmap();
            return;
        }

        float scale = MathF.Min(_frameBuffer.Width, _frameBuffer.Height) * 0.45f / radius;
        
        if (scene.Settings.ShowFilledTriangles) 
        {
            foreach (var surface in scene.Surfaces)
            foreach (var triangle in surface.Mesh.Triangles)
            {
                var a = ProjectToScreen(triangle.A, center, scale);
                var b = ProjectToScreen(triangle.B, center, scale);
                var c = ProjectToScreen(triangle.C, center, scale);
                
                _rasterizer!.DrawTriangle(a, b, c, scene.Material, scene.Light, scene.Settings.EnableNormalMapping);
            }
        }
        
        if (scene.Settings.ShowTriangleMesh)
        {
            foreach (var surface in scene.Surfaces)
            foreach (var triangle in surface.Mesh.Triangles)
            {
                var a = ProjectToScreen(triangle.A, center, scale);
                var b = ProjectToScreen(triangle.B, center, scale);
                var c = ProjectToScreen(triangle.C, center, scale);

                _rasterizer!.DrawLine(a, b, Colors.LightSlateGray);
                _rasterizer.DrawLine(b, c, Colors.LightSlateGray);
                _rasterizer.DrawLine(c, a, Colors.LightSlateGray);
            }
        }
        
        if (scene.Settings.ShowBezierPolygons)
        {
            foreach (var points in scene.Surfaces.Select(surface => surface.Surface.TransformedControlPoints))
            {
                for (var v = 0; v < 4; v++)
                for (var u = 0; u < 3; u++)
                {
                    var a = ProjectToScreen(points[u, v], center, scale);
                    var b = ProjectToScreen(points[u + 1, v], center, scale);
                    
                    _rasterizer!.DrawLine(a, b, Colors.DarkOrange);
                }
                
                for (var u = 0; u < 4; u++)
                for (var v = 0; v < 3; v++)
                {
                    var a = ProjectToScreen(points[u, v], center, scale);
                    var b = ProjectToScreen(points[u, v + 1], center, scale);

                    _rasterizer!.DrawLine(a, b, Colors.DarkOrange);
                }
            }
        }
            
        _frameBuffer.CopyPixelsToBitmap();
    }
    
    public void Dispose()
    {
        _frameBuffer?.Dispose();
        
        _frameBuffer = null;
        _zBuffer = null;
        _rasterizer = null;
    }
    
    // ---
    
    private void EnsureBuffers(int width, int height)
    {
        if (_frameBuffer is not null && _frameBuffer.Width == width && _frameBuffer.Height == height)
            return;
        
        _frameBuffer?.Dispose();
        
        _frameBuffer = new FrameBuffer(width, height);
        _zBuffer = new ZBuffer(width, height);
        _rasterizer = new TriangleRasterizer(_frameBuffer, _zBuffer);
    }
    
    private ScreenVertex ProjectToScreen(Vector3 position, Vector3 center, float scale)
    {
        var relative = position - center;

        return new ScreenVertex(
            _frameBuffer!.Width * 0.5f + relative.X * scale,
            _frameBuffer.Height * 0.5f - relative.Y * scale,
            relative.Z
        );
    }
    
    private ScreenVertex ProjectToScreen(Vertex vertex, Vector3 center, float scale)
    {
        var transformed = vertex.Transformed;
        var screen = ProjectToScreen(transformed.Position, center, scale);

        return screen with
        {
            U = vertex.U,
            V = vertex.V,
            WorldPosition = transformed.Position,
            Normal = transformed.Normal,
            TangentU = transformed.TangentU,
            TangentV = transformed.TangentV
        };
    }
}