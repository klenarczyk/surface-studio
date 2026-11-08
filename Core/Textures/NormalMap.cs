using System.Numerics;

namespace Core.Textures;

public class NormalMap(Texture texture)
{
    public int Width => texture.Width;
    public int Height => texture.Height;

    public Vector3 Sample(float u, float v)
    {
        var encoded = texture.Sample(u, v);

        var normal = new Vector3(
            encoded.X * 2f - 1f,
            encoded.Y * 2f - 1f,
            encoded.Z * 2f - 1f
        );

        return normal.LengthSquared() < 1e-8 
            ? Vector3.UnitZ 
            : Vector3.Normalize(normal);
    }
}