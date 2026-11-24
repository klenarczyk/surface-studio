using System.Numerics;
using Core.Textures;

namespace Core.Model;

public class Material
{
    public MaterialColorMode ColorMode { get; set; } = MaterialColorMode.SolidColor;
    public bool EnableNormalMapping { get; set; }
    
    public Vector3 Color { get; set; } = Vector3.One;

    public string? TextureName { get; set; } = "Default";
    public Texture? Texture { get; set; } = Texture.CreateCheckerboard();
    
    public string? NormalMapName { get; set; }
    public NormalMap? NormalMap { get; set; }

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