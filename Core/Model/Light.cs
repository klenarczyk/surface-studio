using System.Numerics;

namespace Core.Model;

public class Light
{
    public Vector3 Position { get; set; } = Vector3.UnitZ * -10;

    public Vector3 Color { get; set; } = Vector3.One;
    
    public bool IsAnimating { get; set; }
}