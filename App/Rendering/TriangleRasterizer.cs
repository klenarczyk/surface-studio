using System;
using App.Rendering.Geometry;
using App.Rendering.Rasterization;
using Avalonia.Media;
using Core.Model;

namespace App.Rendering;
public class TriangleRasterizer(FrameBuffer frameBuffer, ZBuffer depthBuffer)
{
    private readonly EdgeTable _edgeTable = new();
    private readonly ScanlineFiller _scanlineFiller = new(frameBuffer, depthBuffer);

    /// <summary>
    /// Draws a filled triangle using the Active Edge Table with Vertex Sorting algorithm
    /// and barycentric coordinate interpolation.
    /// </summary>
    public void DrawTriangle(
        ScreenVertex a, ScreenVertex b, ScreenVertex c,
        Material material, Light light, bool enableNormalMapping,
        RenderTile tile)
    {
        _edgeTable.Initialize(a, b, c);

        for (int y = _edgeTable.MinY; y < _edgeTable.MaxY; y++)
        {
            _edgeTable.PrepareScanLine(y);

            if (y >= 0 && y < frameBuffer.Height)
            {
                var edges = _edgeTable.ActiveEdges;

                for (var i = 0; i + 1 < edges.Count; i += 2)
                {
                    _scanlineFiller.FillSpan(
                        y, edges[i].CurrentX, edges[i + 1].CurrentX,
                        a, b, c,
                        material, light, enableNormalMapping,
                        tile
                    );
                }
            }

            _edgeTable.AdvanceToNextScanline();
        }
    }

    /// <summary>
    /// Draws a line between to screen vertices using Bresenham's algorithm
    /// </summary>
    public void DrawLine(ScreenVertex a, ScreenVertex b, Color color)
    {
        var x0 = (int)a.X;
        var y0 = (int)a.Y;
        var x1 = (int)b.X;
        var y1 = (int)b.Y;
        
        float depth = a.Z;
        const float depthBias = 1e-2f;
        
        int dx = Math.Abs(x1 - x0);
        int dy = -Math.Abs(y1 - y0);
        
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;

        int error = dx + dy;

        int steps = Math.Max(dx, -dy);
        float depthStep = steps > 0 ? (b.Z - a.Z) / steps : 0f;
        
        while (true)
        {
            if (depthBuffer.TestDepth(x0, y0, depth - depthBias))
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
}