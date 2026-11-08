using System;
using System.Numerics;
using Avalonia.Media;
using Core.Algorithms;
using Core.Model;
using Core.Rendering;

namespace App.Rendering;

public class TriangleRasterizer(FrameBuffer frameBuffer, ZBuffer depthBuffer)
{
    public void DrawTriangle(
        ScreenVertex a, ScreenVertex b, ScreenVertex c, 
        Material material, Light light, bool enableNormalMapping)
    {
        float area = Edge(a, b, c.X, c.Y);

        if (Math.Abs(area) < 1e-4) 
            return;
        
        int minX = Math.Max(
            0, (int)MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X)))
        );

        int maxX = Math.Min(
            frameBuffer.Width - 1,
            (int)MathF.Ceiling(MathF.Max(a.X, MathF.Max(b.X, c.X)))
        );

        int minY = Math.Max(
            0, (int)MathF.Floor(MathF.Min(a.Y, Math.Min(b.Y, c.Y)))
        );

        int maxY = Math.Min(
            frameBuffer.Height - 1,
            (int)MathF.Ceiling(MathF.Max(a.Y, Math.Max(b.Y, c.Y)))
        );
        
        for (int y = minY; y <= maxY; y++)
        for (int x = minX; x <= maxX; x++)
        {
            float px = x + 0.5f;
            float py = y + 0.5f;

            float w0 = Edge(b, c, px, py) / area;
            float w1 = Edge(c, a, px, py) / area;
            float w2 = Edge(a, b, px, py) / area;
            
            if (w0 < 0 || w1 < 0 || w2 < 0)
                continue;
            
            float depth = w0 * a.Z + w1 * b.Z + w2 * c.Z;

            if (!depthBuffer.TrySetDepth(x, y, depth))
                continue;
            
            float u = w0 * a.U + w1 * b.U + w2 * c.U;
            float v = w0 * a.V + w1 * b.V + w2 * c.V;
            
            var position = w0 * a.WorldPosition + w1 * b.WorldPosition + w2 * c.WorldPosition;
            var normal = w0 * a.Normal + w1 * b.Normal + w2 * c.Normal;
            
            normal = normal.LengthSquared() > 1e-8 
                ? Vector3.Normalize(normal) 
                : Vector3.UnitZ;

            if (enableNormalMapping && material.NormalMap != null)
            {
                var tangentU = w0 * a.TangentU + w1 * b.TangentU + w2 * c.TangentU;
                var tangentV = w0 * a.TangentV + w1 * b.TangentV + w2 * c.TangentV;
                
                var textureNormal = material.NormalMap.Sample(u, v);
                normal = NormalMapping.Apply(textureNormal, normal, tangentU, tangentV);
            }
            
            var objectColor = material.GetColor(u, v);

            var color = LightingCalculator.CalculateColor(position, normal, objectColor, material, light);
            var red = (byte)Math.Clamp((int)MathF.Round(color.X * 255f), 0, 255);
            var green = (byte)Math.Clamp((int)MathF.Round(color.Y * 255f), 0, 255);
            var blue = (byte)Math.Clamp((int)MathF.Round(color.Z * 255f), 0, 255);
            
            frameBuffer.SetPixel(x, y, Color.FromRgb(red, green, blue));
        }
    }
    
    public void DrawLine(ScreenVertex a, ScreenVertex b, Color color)
    {
        var x0 = (int)a.X;
        var y0 = (int)a.Y;
        var x1 = (int)b.X;
        var y1 = (int)b.Y;
        
        float depth = a.Z;
        
        // Bresenham's algorithm
        int dx = Math.Abs(x1 - x0);
        int dy = -Math.Abs(y1 - y0);
        
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;

        int error = dx + dy;

        int steps = Math.Max(dx, -dy);
        float depthStep = steps > 0 ? (b.Z - a.Z) / steps : 0f;
        
        while (true)
        {
            if (depthBuffer.TestDepth(x0, y0, depth - 1e-2f))
                frameBuffer.SetPixel(x0, y0, color);

            if (x0 == x1 && y0 == y1)
                break;

            int doubledError = 2 * error;

            if (doubledError >= dy)
            {
                error += dy;
                x0 += sx;
            }

            if (doubledError <= dx)
            {
                error += dx;
                y0 += sy;
            }

            depth += depthStep;
        }
    }
    
    private static float Edge(ScreenVertex a, ScreenVertex b, float x, float y)
        => (x - a.X) * (b.Y - a.Y) - (y - a.Y) * (b.X - a.X);
}