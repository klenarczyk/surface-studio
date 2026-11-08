using System.Numerics;
using Core.Textures;

namespace Core.Model;

public class Material
{
    public MaterialColorMode ColorMode { get; set; } = MaterialColorMode.SolidColor;
    
    public Vector3 Color { get; set; } = Vector3.One;
    
    public Texture? Texture { get; set; }
    public NormalMap? NormalMap { get; set; }
    
    public float Diffuse { get; set; } = 0.7f;
    public float Specular { get; set; } = 0.3f;
    public float Shininess { get; set; } = 32f;

    public Vector3 GetColor(float u, float v) => ColorMode switch
    {
        MaterialColorMode.Texture when Texture != null 
            => Texture.Sample(u, v), 
        
        _ => Color
    };
}

public enum MaterialColorMode
{
    SolidColor, Texture
}