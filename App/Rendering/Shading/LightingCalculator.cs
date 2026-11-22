using System;
using System.Numerics;
using Core.Model;

namespace App.Rendering.Shading;

public static class LightingCalculator
{
    public static Vector3 CalculateColor(
        Vector3 position, Vector3 normal, 
        Vector3 objectColor, 
        Light light, SceneSettings settings)
    {
        normal = NormalizeOrDefault(normal);
        
        if (normal == Vector3.Zero) 
            return Vector3.Zero;
        
        var viewDirection = -Vector3.UnitZ;
        var lightDirection = NormalizeOrDefault(light.Position - position);
        
        if (normal.Z > 0f) normal = -normal; // Make normals face the camera (-Z)
        
        float nDotL = MathF.Max(0f, Vector3.Dot(normal, lightDirection));
        var specular = 0.0f;

        if (nDotL > 0f)
        {
            var reflectionDirection = NormalizeOrDefault(
                2f * Vector3.Dot(normal, lightDirection) * normal - lightDirection
            );
            
            float vDotR = MathF.Max(0f, Vector3.Dot(viewDirection, reflectionDirection));
            float shininess = Math.Clamp(settings.Shininess, 1f, 100f);
            
            specular = MathF.Pow(vDotR, shininess);
        }
        
        float diffuse = Math.Clamp(settings.Diffuse, 0f, 1f);
        float specularStrength = Math.Clamp(settings.Specular, 0f, 1f);

        const float ambient = 0.1f;
        
        float intensity = ambient + diffuse * nDotL + specular * specularStrength;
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