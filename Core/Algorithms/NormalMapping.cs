using System.Numerics;

namespace Core.Algorithms;

public static class NormalMapping
{
    public static Vector3 Apply(Vector3 textureNormal, Vector3 surfaceNormal, Vector3 tangentU, Vector3 tangentV)
    {
        surfaceNormal = NormalizeOrDefault(surfaceNormal);
        tangentU = NormalizeOrDefault(tangentU);
        tangentV = NormalizeOrDefault(tangentV);
        
        var transformedNormal = 
            tangentU * textureNormal.X + 
            tangentV * textureNormal.Y + 
            surfaceNormal * textureNormal.Z;
        
        return Vector3.Normalize(transformedNormal);
    }

    private static Vector3 NormalizeOrDefault(Vector3 vector)
    {
        return vector.LengthSquared() < 1e-8 
            ? Vector3.UnitZ 
            : Vector3.Normalize(vector);
    }
}