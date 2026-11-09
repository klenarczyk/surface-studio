using System;

namespace App.Rendering;

public class ZBuffer(int width, int height)
{
    private readonly float[] _depth = new float[width * height];
    
    public void Clear() => Array.Fill(_depth, float.PositiveInfinity);

    public bool TestDepth(int x, int y, float depth)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        int idx = GetIndex(x, y);
        return depth < _depth[idx];
    }
    
    public bool TrySetDepth(int x, int y, float depth)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        int idx = GetIndex(x, y);

        if (depth >= _depth[idx])
            return false;

        _depth[idx] = depth;
        return true;
    }
    
    private int GetIndex(int x, int y) => y * width + x;
}