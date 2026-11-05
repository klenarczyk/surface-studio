using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace App.Rendering;

public class FrameBuffer : IDisposable
{
    private readonly WriteableBitmap _bitmap;
    private readonly byte[] _pixels;
    
    public int Width { get; }
    public int Height { get; }

    public FrameBuffer(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;

        _bitmap = new WriteableBitmap(
            new PixelSize(width, height),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Unpremul
        );
        
        _pixels = new byte[width * height * 4];
    }

    public void Draw(DrawingContext context, Rect destination)
        => context.DrawImage(_bitmap, destination);

    public Color GetPixel(int x, int y)
    {
        if (x < 0 || x >= Width) throw new ArgumentOutOfRangeException(nameof(x));
        if (y < 0 || y >= Height) throw new ArgumentOutOfRangeException(nameof(y));
        
        int idx = (y * Width + x) * 4;
        return Color.FromArgb(_pixels[idx + 3], _pixels[idx + 2], _pixels[idx], _pixels[idx + 1]);
    }
    
    public void SetPixel(int x, int y, Color color)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;
        
        int idx = (y * Width + x) * 4;
        
        _pixels[idx] = color.B;
        _pixels[idx + 1] = color.G;
        _pixels[idx + 2] = color.R;
        _pixels[idx + 3] = color.A;
    }
    
    public void Clear(Color color)
    {
        for (var i = 0; i < _pixels.Length; i += 4)
        {
            _pixels[i] = color.B;
            _pixels[i + 1] = color.G;
            _pixels[i + 2] = color.R;
            _pixels[i + 3] = color.A;
        }
    }

    public void CopyPixelsToBitmap()
    {
        using var locked = _bitmap.Lock();
        int stride = Width * 4;

        for (var y = 0; y < Height; y++)
        {
            Marshal.Copy(
                _pixels,
                y * stride,
                locked.Address + y * locked.RowBytes,
                stride
            );
        }
    }

    public void Dispose()
    {
        _bitmap.Dispose();
    }
}