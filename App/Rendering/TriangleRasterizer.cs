using System;
using Avalonia.Media;

namespace App.Rendering;

public class TriangleRasterizer(FrameBuffer frameBuffer, ZBuffer depthBuffer)
{
    public void DrawTriangle(ScreenVertex a, ScreenVertex b, ScreenVertex c, Color color)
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
            
            if (depthBuffer.TrySetDepth(x, y, depth))
                frameBuffer.SetPixel(x, y, color);
        }
    }
    
    private static float Edge(ScreenVertex a, ScreenVertex b, float x, float y)
        => (x - a.X) * (b.Y - a.Y) - (y - a.Y) * (b.X - a.X);
}