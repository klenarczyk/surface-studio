using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using App.Rendering.Geometry;
using App.Rendering.Rasterization;
using Avalonia;
using Avalonia.Media;
using Core.Algorithms;
using Core.Geometry;
using Core.Model;

namespace App.Rendering;

public class SceneRenderer : IDisposable
{
    private static readonly Color BackgroundColor = Color.Parse("#F0F2F5");
    private const float LightOverlayZ = -100f;
    
    private FrameBuffer? _frameBuffer;
    private ZBuffer? _zBuffer;
    private SceneRasterizer? _rasterizer;
    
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
            const int tileSize = 32;

            var tiles = CreateTiles(
                _frameBuffer!.Width,
                _frameBuffer.Height,
                tileSize
            );
            
            foreach (var surface in scene.Surfaces)
            foreach (var triangle in surface.Mesh.Triangles)
            {
                var projected = new ProjectedTriangle(
                    ProjectToScreen(triangle.A, center, scale),
                    ProjectToScreen(triangle.B, center, scale),
                    ProjectToScreen(triangle.C, center, scale),
                    surface.Material
                );

                AssignTriangleToTiles(projected, tiles);
            }
            
            Parallel.ForEach(tiles, tile =>
            {
                var rasterizer = new SceneRasterizer(
                    _frameBuffer!,
                    _zBuffer!
                );

                foreach (var triangle in tile.Triangles)
                {
                    rasterizer.DrawTriangle(
                        triangle.A, triangle.B, triangle.C,
                        triangle.Material, scene.Light,
                        scene.Settings, tile
                    );
                }
            });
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
            
        if (scene.Settings.ShowLightPath)
        {
            DrawLightPath(scene.Light, center, scale);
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
        _rasterizer = new SceneRasterizer(_frameBuffer, _zBuffer);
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
    
    private static List<RenderTile> CreateTiles(int width, int height, int tileSize)
    {
        List<RenderTile> tiles = [];

        for (var y = 0; y < height; y += tileSize)
        for (var x = 0; x < width; x += tileSize)
        {
            tiles.Add(new RenderTile(
                x, y,
                Math.Min(tileSize, width - x),
                Math.Min(tileSize, height - y))
            );
        }

        return tiles;
    }
    
    private static void AssignTriangleToTiles(ProjectedTriangle triangle, List<RenderTile> tiles)
    {
        float minX = MathF.Min(triangle.A.X, MathF.Min(triangle.B.X, triangle.C.X));
        float maxX = MathF.Max(triangle.A.X, MathF.Max(triangle.B.X, triangle.C.X));

        float minY = MathF.Min(triangle.A.Y, MathF.Min(triangle.B.Y, triangle.C.Y));
        float maxY = MathF.Max(triangle.A.Y, MathF.Max(triangle.B.Y, triangle.C.Y));

        foreach (var tile in tiles)
        {
            if (maxX < tile.X || minX >= tile.X + tile.Width ||
                maxY < tile.Y || minY >= tile.Y + tile.Height)
            {
                continue;
            }

            tile.Triangles.Add(triangle);
        }
    }

    // -
    
    private void DrawLightPath(Light light, Vector3 center, float scale)
    {
        if (_rasterizer is null) return;

        var pathColor = Colors.LightSlateGray;
        var lightColor = Colors.DarkOrange;

        if (light.AnimationPath.UseBSpline)
        {
            var segments = light.AnimationPath.GetBSplineSegments();
            const int stepsPerSegment = 24;

            for (var s = 0; s < segments.Count; s++)
            {
                var seg = segments[s];
                var prev = ProjectOverlayPoint(seg.Evaluate(0f), center, scale);

                for (var i = 1; i <= stepsPerSegment; i++)
                {
                    float t = i / (float)stepsPerSegment;
                    var current = ProjectOverlayPoint(seg.Evaluate(t), center, scale);

                    _rasterizer.DrawLine(prev, current, pathColor);
                    prev = current;
                }
            }
        }
        else
        {
            const int segments = 64;

            var prev = ProjectOverlayPoint(light.AnimationPath.Evaluate(0f), center, scale);
            var first = prev;

            for (var i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                var current = ProjectOverlayPoint(light.AnimationPath.Evaluate(t), center, scale);

                _rasterizer.DrawLine(prev, current, pathColor);
                prev = current;
            }

            _rasterizer.DrawLine(prev, first, pathColor);
        }

        if (light.Type == LightType.Infinity)
        {
            var centerScreen = ProjectOverlayPoint(Vector3.Zero, center, scale);
            var cx = (int)MathF.Round(centerScreen.X);
            var cy = (int)MathF.Round(centerScreen.Y);

            _rasterizer.DrawCircle(cx, cy, 6, lightColor);
            return;
        }

        var positions = light.GetPositions(light.AnimationProgress);

        foreach (var pos in positions)
        {
            var lightScreen = ProjectOverlayPoint(pos, center, scale);
            var cx = (int)MathF.Round(lightScreen.X);
            var cy = (int)MathF.Round(lightScreen.Y);

            _rasterizer.DrawCircle(cx, cy, 5, lightColor);
        }

        foreach (var pos in positions)
        {
            var lightScreen = ProjectOverlayPoint(pos, center, scale);
            var cx = (int)MathF.Round(lightScreen.X);
            var cy = (int)MathF.Round(lightScreen.Y);

            _rasterizer.DrawCircle(cx, cy, 5, lightColor);
        }
    }

    private ScreenVertex ProjectOverlayPoint(Vector3 point, Vector3 center, float scale)
        => ProjectToScreen(point with { Z = LightOverlayZ }, center, scale);
}