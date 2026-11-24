using System.Numerics;

namespace Core.Textures;

public class Texture
{
    private readonly Vector3[] _pixels;
    
    public int Width { get; }
    public int Height { get; }

    public Texture(int width, int height, Vector3[] pixels)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        if (pixels.Length != width * height)
            throw new ArgumentException("Invalid pixel array size.");
        
        Width = width;
        Height = height;
        _pixels = pixels;
    }

    public Vector3 Sample(float u, float v)
    {
        u = Math.Clamp(u, 0f, 1f);
        v = Math.Clamp(v, 0f, 1f);

        float x = u * (Width - 1);
        float y = (1f - v) * (Height - 1);

        var x0 = (int)MathF.Floor(x);
        var y0 = (int)MathF.Floor(y);

        int x1 = Math.Min(x0 + 1, Width - 1);
        int y1 = Math.Min(y0 + 1, Height - 1);
        
        float tx = x - x0;
        float ty = y - y0;
        
        var top = Vector3.Lerp(
            _pixels[y0 * Width + x0],
            _pixels[y0 * Width + x1],
            tx
        );

        var bottom = Vector3.Lerp(
            _pixels[y1 * Width + x0],
            _pixels[y1 * Width + x1],
            tx
        );

        return Vector3.Lerp(top, bottom, ty);
    }
    
    // -
    
    public static Texture CreateCheckerboard()
    {
        var cA = new Vector3(0.92f, 0.92f, 0.92f);
        var cB = new Vector3(0.22f, 0.24f, 0.28f);

        const int width = 256;
        const int height = 256;
        
        const int cellW = width / 8;
        const int cellH = height / 8;

        var pixels = new Vector3[width * height];

        for (var y = 0; y < height; y++)
        {
            int cy = y / cellH;
            int rowOffset = y * width;

            for (var x = 0; x < width; x++)
            {
                int cx = x / cellW;
                pixels[rowOffset + x] = (cx + cy) % 2 == 0 ? cA : cB;
            }
        }

        return new Texture(width, height, pixels);
    }
}