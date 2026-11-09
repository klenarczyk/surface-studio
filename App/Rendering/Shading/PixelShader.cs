using System;
using System.Numerics;
using App.Rendering.Rasterization;
using Avalonia.Media;
using Core.Algorithms;
using Core.Model;

namespace App.Rendering.Shading;

public static class PixelShader
{
    public static Color Shade(PixelAttributes pixel, Material material, Light light, bool enableNormalMapping)
    {
        var normal = pixel.Normal;
        
        if (enableNormalMapping && material.NormalMap != null)
        {
            var textureNormal = material.NormalMap.Sample(pixel.U, pixel.V);

            normal = NormalMapping.Apply(
                textureNormal, normal, 
                pixel.TangentU, pixel.TangentV
            );
        }

        var objectColor = material.GetColor(pixel.U, pixel.V);

        var color = LightingCalculator.CalculateColor(
            pixel.WorldPosition, normal,
            objectColor, material, light
        );

        byte red = ToByte(color.X);
        byte green = ToByte(color.Y);
        byte blue = ToByte(color.Z);
        
        return Color.FromRgb(red, green, blue);
    }

    private static byte ToByte(float value)
    {
        return (byte)Math.Clamp((int)MathF.Round(value * 255f), 0, 255);
    }
}