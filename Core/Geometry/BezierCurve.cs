using System.Numerics;

namespace Core.Geometry;

public class BezierCurve
{
    public List<Vector3> ControlPoints { get; } = [];
    
    public bool UseBSpline { get; set; }
    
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

        if (UseBSpline) return EvaluateBSpline(t);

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
    
    // -

    public List<CubicBezierSegment> GetBSplineSegments()
        => ToClosedBSplineBezierSegments(ControlPoints);

    private Vector3 EvaluateBSpline(float t)
    {
        var segments = ToClosedBSplineBezierSegments(ControlPoints);
        
        if (segments.Count == 0)
            return ControlPoints[0];

        float scaledT = t * segments.Count;
        int segmentIdx = Math.Min((int)scaledT, segments.Count - 1);
        float localT = t >= 1f ? 1f : scaledT - segmentIdx;

        return segments[segmentIdx].Evaluate(localT);
    }

    public sealed record CubicBezierSegment(Vector3 P0, Vector3 P1, Vector3 P2, Vector3 P3)
    {
        public Vector3 Evaluate(float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            float u = 1f - t;
            float tt = t * t;
            float uu = u * u;

            return uu * u * P0
                   + 3f * uu * t * P1
                   + 3f * u * tt * P2
                   + tt * t * P3;
        }
    }

    public static List<CubicBezierSegment> ToClosedBSplineBezierSegments(IReadOnlyList<Vector3> closedPoints)
    {
        int uniqueCount = closedPoints.Count > 1 && closedPoints[0] == closedPoints[^1]
            ? closedPoints.Count - 1
            : closedPoints.Count;

        var segments = new List<CubicBezierSegment>(uniqueCount);

        for (var k = 0; k < uniqueCount; k++)
        {
            var q0 = closedPoints[k % uniqueCount];
            var q1 = closedPoints[(k + 1) % uniqueCount];
            var q2 = closedPoints[(k + 2) % uniqueCount];
            var q3 = closedPoints[(k + 3) % uniqueCount];

            var m01 = 0.5f * (q0 + q1);
            var m12 = 0.5f * (q1 + q2);
            var n012 = 0.5f * (m01 + m12);

            var b0 = 1f / 3f * q1 + 2f / 3f * n012;
            var b1 = 2f / 3f * q1 + 1f / 3f * q2;
            var b2 = 1f / 3f * q1 + 2f / 3f * q2;
            var b3 = 1f / 6f * q1 + 2f / 3f * q2 + (1f / 6f) * q3;

            segments.Add(new CubicBezierSegment(b0, b1, b2, b3));
        }

        return segments;
    }
}