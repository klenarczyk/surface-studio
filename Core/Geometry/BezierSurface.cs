using System.Numerics;

namespace Core.Geometry;

public sealed class BezierSurface
{
    public Vector3[,] ControlPoints { get; }

    public BezierSurface(Vector3[,] controlPoints)
    {
        if (controlPoints.GetLength(0) != 4 || controlPoints.GetLength(1) != 4)
            throw new ArgumentException("A cubic Bezier surface requires 16 control points.");
        
        ControlPoints = controlPoints;
    }

    // ---
    
    public Vector3 Evaluate(float u, float v)
    {
        throw new NotImplementedException();
    }

    public Vector3 EvaluateTangentU(float u, float v)
    {
        throw new NotImplementedException();
    }

    public Vector3 EvaluateTangentV(float u, float v)
    {
        throw new NotImplementedException();
    }

    public Vector3 EvaluateNormal(float u, float v)
    {
        throw new NotImplementedException();
    }
}