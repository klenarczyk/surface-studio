using System;

namespace App.Rendering;

public class ZBuffer(int width, int height)
{
    private readonly float[] _depth = new float[width * height];
    
    public int Width { get; } = width;
    public int Height { get; } = height;
    
    public void Clear() => Array.Fill(_depth, float.PositiveInfinity);

    public bool TrySetDepth(int x, int y, float depth)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return false;

        int idx = y * Width + x;

        if (depth >= _depth[idx])
            return false;

        _depth[idx] = depth;
        return true;
    }
}