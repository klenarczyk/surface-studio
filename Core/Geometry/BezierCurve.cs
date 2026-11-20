using System.Numerics;

namespace Core.Geometry;

public class BezierCurve
{
    public List<Vector3> ControlPoints { get; } = [];
    
    public int SegmentCount => (ControlPoints.Count - 1) / 3;

    public BezierCurve(IEnumerable<Vector3> controlPoints)
    {
        ControlPoints.AddRange(controlPoints);
        
        if (ControlPoints.Count< 7 || (ControlPoints.Count - 1) % 3 != 0)
        {
            throw new ArgumentException(
                "A closed cubic Bezier curve requires at least 7 control points and a count of 3n + 1."
            );
        }

        if (ControlPoints[0] != ControlPoints[^1])
            throw new ArgumentException("The Bezier curve must be closed (last point must equal first point).");
    }
    
    public Vector3 Evaluate(float t)
    {
        t = Math.Clamp(t, 0f, 1f);

        float scaledT = t * SegmentCount;

        int segment = Math.Min((int)scaledT, SegmentCount - 1);

        float localT = t >= 1f ? 1f : scaledT - segment;

        int index = segment * 3;

        var p0 = ControlPoints[index];
        var p1 = ControlPoints[index + 1];
        var p2 = ControlPoints[index + 2];
        var p3 = ControlPoints[index + 3];

        float oneMinusT = 1f - localT;

        return
            oneMinusT * oneMinusT * oneMinusT * p0 +
            3f * oneMinusT * oneMinusT * localT * p1 +
            3f * oneMinusT * localT * localT * p2 +
            localT * localT * localT * p3;
    }
}