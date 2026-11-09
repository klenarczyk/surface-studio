using System;
using System.Numerics;
using Core.Model;

namespace App.Rendering.Shading;

public static class LightingCalculator
{
    public static Vector3 CalculateColor(
        Vector3 position, Vector3 normal, 
        Vector3 objectColor, 
        Material material, Light light)
    {
        normal = NormalizeOrDefault(normal);
        
        var viewDirection = -Vector3.UnitZ;
        var lightDirection = NormalizeOrDefault(light.Position - position);
        
        float nDotL = MathF.Max(0f, Vector3.Dot(normal, lightDirection));
        
        var reflectionDirection = NormalizeOrDefault(
            2f * Vector3.Dot(normal, lightDirection) * normal - lightDirection
        );
        
        float vDotR = MathF.Max(0f, Vector3.Dot(viewDirection, reflectionDirection));

        float diffuse = Math.Clamp(material.Diffuse, 0f, 1f);
        float specularStrength = Math.Clamp(material.Specular, 0f, 1f);

        float specular = nDotL > 0f
            ? MathF.Pow(vDotR, Math.Clamp(material.Shininess, 1f, 100f))
            : 0f;
        
        float intensity = diffuse * nDotL + specular * specularStrength;
        var result = objectColor * light.Color * intensity;
        
        return Vector3.Clamp(result, Vector3.Zero, Vector3.One);
    }

    private static Vector3 NormalizeOrDefault(Vector3 vector)
    {
        return vector.LengthSquared() < 1e-20
            ? Vector3.Zero 
            : Vector3.Normalize(vector);
    }
}