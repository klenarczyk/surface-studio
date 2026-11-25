using System;
using System.Collections.Generic;
using System.Numerics;
using App.Rendering.Rasterization;
using Avalonia.Media;
using Core.Algorithms;
using Core.Model;

namespace App.Rendering.Shading;

public static class PixelShader
{
    public static Color Shade(
        PixelAttributes pixel,
        Material material, Light light,
        SceneSettings settings,
        IReadOnlyList<Vector3>? lightPositions = null)
    {
        var normal = pixel.Normal;

        if (material is { EnableNormalMapping: true, NormalMap: not null })
        {
            var textureNormal = material.NormalMap.Sample(pixel.U, pixel.V);

            normal = NormalMapping.Apply(
                textureNormal, normal,
                pixel.TangentU, pixel.TangentV
            );
        }

        var objectColor = material.GetColor(pixel.U, pixel.V);

        var color = lightPositions is { Count: > 0 }
            ? LightingCalculator.CalculateColor(pixel.WorldPosition, normal, objectColor, lightPositions, light, settings)
            : LightingCalculator.CalculateColor(pixel.WorldPosition, normal, objectColor, light, settings);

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