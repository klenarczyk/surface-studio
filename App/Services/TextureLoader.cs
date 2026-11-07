using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Core.Textures;

namespace App.Services;

public static class TextureLoader
{
    public static Texture Load(Stream stream)
    {
        using var bitmap = new Bitmap(stream);

        int width = bitmap.PixelSize.Width;
        int height = bitmap.PixelSize.Height;
        int stride = width * 4;

        var bytes = new byte[stride * height];
        var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);

        try
        {
            bitmap.CopyPixels(
                new PixelRect(0, 0, width, height),
                handle.AddrOfPinnedObject(),
                bytes.Length,
                stride
            );
        }
        finally
        {
            handle.Free();
        }

        var pixels = new Vector3[width * height];

        for (var i = 0; i < pixels.Length; i++)
        {
            int offset = i * 4;

            float blue = bytes[offset] / 255f;
            float green = bytes[offset + 1] / 255f;
            float red = bytes[offset + 2] / 255f;
            float alpha = bytes[offset + 3] / 255f;
            
            pixels[i] = new Vector3(
                red * alpha + (1f - alpha),
                green * alpha + (1f - alpha),
                blue * alpha + (1f - alpha)
            );
        }

        return new Texture(width, height, pixels);
    }
}