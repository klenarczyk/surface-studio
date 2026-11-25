using System.Numerics;
using Core.Geometry;

namespace Core.Model;

public enum LightType
{
    Infinity, Point, Reflector
}

public class Light
{
    public const int MinLights = 1;
    public const int MaxLights = 4;
    public const float MinReflectorExponent = 5f;
    public const float MaxReflectorExponent = 100f;

    public LightType Type { get; set; } = LightType.Point;
    
    public int LightCount
    {
        get;
        set => field = Math.Clamp(value, MinLights, MaxLights);
    } = 1;

    public float ReflectorExponent
    {
        get;
        set => field = Math.Clamp(value, MinReflectorExponent, MaxReflectorExponent);
    } = 32f;
    
    public Vector3 Position { get; set; } = new(-2f, 0, -3f);
    public Vector3 Color { get; set; } = Vector3.One;

    public float Height
    {
        get => Position.Z;
        set => Position = Position with { Z = value };
    }
    
    public bool IsAnimating { get; set; }
    public float AnimationProgress { get; set; }
    public BezierCurve AnimationPath { get; set; } = new([
        new Vector3(-2f,  0f, 0f),
        new Vector3(-2f,  2f, 0f),
        new Vector3( 0f,  2f, 0f),
        new Vector3( 2f,  0f, 0f),
        new Vector3( 2f, -2f, 0f),
        new Vector3(-2f, -2f, 0f),
        new Vector3(-2f,  0f, 0f)
    ]);
    
    public IReadOnlyList<Vector3> GetPositions(float baseProgress)
    {
        if (Type == LightType.Infinity) return [Vector3.Zero];

        int count = LightCount;
        var positions = new Vector3[count];
        float z = Height;

        for (var i = 0; i < count; i++)
        {
            float t = (baseProgress + i / (float)count) % 1f;
            var evaluated = AnimationPath.Evaluate(t);
            positions[i] = evaluated with { Z = z };
        }

        return positions;
    }
}