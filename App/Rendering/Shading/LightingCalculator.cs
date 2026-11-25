using System;
using System.Collections.Generic;
using System.Numerics;
using Core.Model;

namespace App.Rendering.Shading;

public static class LightingCalculator
{
    private static readonly Vector3 InfinityLightRayDirection = Vector3.UnitZ;

    public static Vector3 CalculateColor(
        Vector3 position, Vector3 normal,
        Vector3 objectColor,
        Light light, SceneSettings settings)
        => CalculateColor(position, normal, objectColor, [light.Position], light, settings);

    public static Vector3 CalculateColor(
        Vector3 position, Vector3 normal,
        Vector3 objectColor,
        IReadOnlyList<Vector3> lightPositions,
        Light light,
        SceneSettings settings)
    {
        normal = NormalizeOrDefault(normal);

        if (normal == Vector3.Zero)
            return Vector3.Zero;

        if (normal.Z > 0f) normal = -normal; // Make normals face the camera (-Z)

        var viewDirection = -Vector3.UnitZ;
        float diffuseCoeff = Math.Clamp(settings.Diffuse, 0f, 1f);
        float specularStrength = Math.Clamp(settings.Specular, 0f, 1f);
        float shininess = Math.Clamp(settings.Shininess, 1f, 100f);
        const float ambient = 0.1f;

        var totalDiffuse = 0f;
        var totalSpecular = 0f;

        if (light.Type == LightType.Infinity)
        {
            var lightDirection = NormalizeOrDefault(-InfinityLightRayDirection);
            float nDotL = MathF.Max(0f, Vector3.Dot(normal, lightDirection));

            totalDiffuse += diffuseCoeff * nDotL;

            if (nDotL > 0f)
            {
                var reflectionDirection = NormalizeOrDefault(
                    2f * Vector3.Dot(normal, lightDirection) * normal - lightDirection
                );

                float vDotR = MathF.Max(0f, Vector3.Dot(viewDirection, reflectionDirection));
                totalSpecular += specularStrength * MathF.Pow(vDotR, shininess);
            }
        }
        else
        {
            float exponent = Math.Clamp(light.ReflectorExponent, Light.MinReflectorExponent, Light.MaxReflectorExponent);

            for (var i = 0; i < lightPositions.Count; i++)
            {
                var lightPos = lightPositions[i];
                var toLight = lightPos - position;
                var lightDirection = NormalizeOrDefault(toLight);

                var attenuation = 1f;
                if (light.Type == LightType.Reflector)
                {
                    var aimDirection = NormalizeOrDefault(Vector3.Zero - lightPos);
                    var toPointDirection = NormalizeOrDefault(position - lightPos);
                    float cosAlpha = MathF.Max(0f, Vector3.Dot(aimDirection, toPointDirection));
                    attenuation = MathF.Pow(cosAlpha, exponent);
                }

                float nDotL = MathF.Max(0f, Vector3.Dot(normal, lightDirection));
                totalDiffuse += attenuation * diffuseCoeff * nDotL;

                if (nDotL > 0f)
                {
                    var reflectionDirection = NormalizeOrDefault(
                        2f * Vector3.Dot(normal, lightDirection) * normal - lightDirection
                    );

                    float vDotR = MathF.Max(0f, Vector3.Dot(viewDirection, reflectionDirection));
                    totalSpecular += attenuation * specularStrength * MathF.Pow(vDotR, shininess);
                }
            }
        }

        float intensity = ambient + totalDiffuse + totalSpecular;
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