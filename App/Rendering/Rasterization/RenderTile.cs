using System.Collections.Generic;
using App.Rendering.Geometry;

namespace App.Rendering.Rasterization;

public class RenderTile(int x, int y, int width, int height)
{
    public int X { get; } = x;
    public int Y { get; } = y;
    public int Width { get; } = width;
    public int Height { get; } = height;

    public List<ProjectedTriangle> Triangles { get; } = [];
}