using System.Numerics;

namespace Core.Model;

public sealed class Material
{
    public Vector3 Color { get; set; } = Vector3.One;

    public float Diffuse { get; set; } = 0.7f;
    
    public float Specular { get; set; } = 0.3f;
    
    public float Shininess { get; set; } = 32f;
}