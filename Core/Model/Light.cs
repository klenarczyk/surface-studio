using System.Numerics;
using Core.Geometry;

namespace Core.Model;

public class Light
{
    public Vector3 Position { get; set; } = new(-2f, 0, -3f);
    public Vector3 Color { get; set; } = Vector3.One;

    public float Height
    {
        get => Position.Z;
        set => Position = Position with { Z = value };
    }
    
    public bool IsAnimating { get; set; }
    public BezierCurve AnimationPath { get; set; } = new([
        new Vector3(-2f,  0f, 0f),
        new Vector3(-2f,  2f, 0f),
        new Vector3( 0f,  2f, 0f),
        new Vector3( 2f,  0f, 0f),
        new Vector3( 2f, -2f, 0f),
        new Vector3(-2f, -2f, 0f),
        new Vector3(-2f,  0f, 0f)
    ]);
}