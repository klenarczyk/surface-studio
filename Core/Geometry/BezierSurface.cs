using System.Numerics;

namespace Core.Geometry;

public class BezierSurface
{
    public Vector3[,] ControlPoints { get; }
    public Vector3[,] TransformedControlPoints { get; }

    public BezierSurface(Vector3[,] controlPoints)
    {
        if (controlPoints.GetLength(0) != 4 || controlPoints.GetLength(1) != 4)
            throw new ArgumentException("A cubic Bezier surface requires 16 control points.");
        
        ControlPoints = controlPoints;
        TransformedControlPoints = (Vector3[,])controlPoints.Clone();
    }

    // ---
    
    public Vector3 Evaluate(float u, float v)
    {
        ValidateParameters(u, v);
        
        var result = Vector3.Zero;

        float[] bu = Bernstein3(u);
        float[] bv = Bernstein3(v);
        
        for (var i = 0; i < 4; i++)
        for (var j = 0; j < 4; j++)
        {
            result += bu[i] * bv[j] * ControlPoints[i, j];
        }

        return result;
    }

    public Vector3 EvaluateTangentU(float u, float v)
    {
        ValidateParameters(u, v);
        
        var result = Vector3.Zero;

        float[] bu = Bernstein2(u);
        float[] bv = Bernstein3(v);
        
        for (var i = 0; i < 3; i++)
        for (var j = 0; j < 4; j++)
        {
            result += bu[i] * bv[j] * (ControlPoints[i + 1, j] - ControlPoints[i, j]);
        }
        
        return result * 3;
    }

    public Vector3 EvaluateTangentV(float u, float v)
    {
        ValidateParameters(u, v);
        
        var result = Vector3.Zero;

        float[] bu = Bernstein3(u);
        float[] bv = Bernstein2(v);
        
        for (var i = 0; i < 4; i++)
        for (var j = 0; j < 3; j++)
        {
            result += bu[i] * bv[j] * (ControlPoints[i, j + 1] - ControlPoints[i, j]);
        }
        
        return result * 3;
    }

    public Vector3 EvaluateNormal(float u, float v)
    {
        var tangentU = EvaluateTangentU(u, v);
        var tangentV = EvaluateTangentV(u, v);
        
        var normal = Vector3.Cross(tangentU, tangentV);
        
        return normal.LengthSquared() > 1e-12
            ? Vector3.Normalize(normal)
            : Vector3.Zero;
    }
    
    // ---

    private static float[] Bernstein3(float t)
    {
        float oneMinusT = 1f - t;
        
        return
        [
            oneMinusT * oneMinusT * oneMinusT,
            3f * t * oneMinusT * oneMinusT,
            3f * t * t * (1f -t),
            t * t * t
        ];
    }
    
    private static float[] Bernstein2(float t)
    {
        float oneMinusT = 1f - t;
        
        return
        [
            oneMinusT * oneMinusT,
            2f * t * oneMinusT,
            t * t
        ];
    }

    private static void ValidateParameters(float u, float v)
    {
        if (u < 0f || u > 1f || v < 0f || v > 1f)
            throw new ArgumentOutOfRangeException(nameof(u), "Surface parameters must be in the range [0, 1].");
    }
}