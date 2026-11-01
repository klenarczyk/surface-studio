using System.Numerics;

namespace Core.Model;

public sealed class Light
{
    public Vector3 Position { get; set; }

    public Vector3 Color { get; set; } = Vector3.One;
    
    public bool IsAnimating { get; set; }
}