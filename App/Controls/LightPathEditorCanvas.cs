using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Core.Algorithms;
using Core.Geometry;
using Core.Model;

namespace App.Controls;

public class LightPathEditorCanvas : ContentControl
{
    private new const double Padding = 24;
    private const double PointRadius = 5;
    private const double SelectionRadius = 12;

    private const double MinX = -10.0;
    private const double MinY = -10.0;
    private const double MaxX = 10.0;
    private const double MaxY = 10.0;
    
    private static readonly Pen BoundsPen = new(Brushes.LightGray);
    private static readonly Pen CurvePen = new(Brushes.Black, 2.5);
    private static readonly Pen PolygonPen = new(Brushes.Gray, 1.2, DashStyle.Dash);
    private static readonly Pen PointPen = new(Brushes.White, 1.5);
    private static readonly Pen LightPen = new(Brushes.Black, 1.5);
    
    private static readonly Pen HelperLinePen = new(Brushes.LightCoral, 1.0, DashStyle.Dash);
    private static readonly Pen DivisionCrossPen = new(Brushes.LightCoral, 1.5);
    private static readonly Pen MidpointCrossPen = new(Brushes.LightCoral, 1.6);

    private const double CrossSize = 4.0;
    
    private static readonly Color[] SegmentColors =
    [
        Color.FromRgb(0xE1, 0x1D, 0x48),
        Color.FromRgb(0xEA, 0x58, 0x0C),
        Color.FromRgb(0x16, 0xA3, 0x4A),
        Color.FromRgb(0x08, 0x91, 0xB2),
        Color.FromRgb(0x25, 0x63, 0xEB),
        Color.FromRgb(0x7C, 0x3A, 0xED)
    ];
    
    private readonly Light _light;
    private readonly Action _onCurveChanged;
    
    private int _selectedPoint = -1;
    
    public LightPathEditorCanvas(Light light, Action onCurveChanged)
    {
        _light = light;
        _onCurveChanged = onCurveChanged;
        
        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;

        var topLeft = WorldToScreen(new Vector3((float)MinX, (float)MaxY, 0));
        var bottomRight = WorldToScreen(new Vector3((float)MaxX, (float)MinY, 0));
        
        context.DrawRectangle(Brushes.White, null, new Rect(Bounds.Size));
        context.DrawRectangle(null, BoundsPen, new Rect(topLeft, bottomRight));
        
        var points = _light.AnimationPath.ControlPoints;

        if (points.Count < 4)
            return;
        
        for (var i = 0; i < points.Count - 1; i++)
        {
            context.DrawLine(
                PolygonPen,
                WorldToScreen(points[i]),
                WorldToScreen(points[i + 1])
            );
        }

        if (_light.AnimationPath.UseBSpline)
        {
            DrawBSplineSegments(context, points);
        }
        else
        {
            const int samples = 64;

            var previous = WorldToScreen(_light.AnimationPath.Evaluate(0f));

            for (var i = 1; i <= samples; i++)
            {
                float t = (float)i / samples;
                var current = WorldToScreen(_light.AnimationPath.Evaluate(t));

                context.DrawLine(CurvePen, previous, current);
                previous = current;
            }
        }
        
        for (var i = 0; i < points.Count - 1; i++)
        {
            var position = WorldToScreen(points[i]);

            var brush = i == _selectedPoint
                ? Brushes.LightCoral
                : Brushes.CornflowerBlue;

            context.DrawEllipse(
                brush,
                PointPen,
                position,
                PointRadius, PointRadius
            );
        }

        var lightPositions = _light.GetPositions(_light.AnimationProgress);

        foreach (var pos in lightPositions)
        {
            context.DrawEllipse(
                Brushes.Orange,
                LightPen,
                WorldToScreen(pos),
                7, 7
            );
        }
    }

    private void DrawBSplineSegments(DrawingContext context, IReadOnlyList<Vector3> controlPoints)
    {
        var segments = BezierCurve.ToClosedBSplineBezierSegments(controlPoints);
        const int stepsPerSegment = 32;

        for (var s = 0; s < segments.Count; s++)
        {
            var seg = segments[s];

            var sp0 = WorldToScreen(seg.P0);
            var sp1 = WorldToScreen(seg.P1);
            var sp2 = WorldToScreen(seg.P2);
            var sp3 = WorldToScreen(seg.P3);
            
            context.DrawLine(HelperLinePen, sp0, sp1);
            context.DrawLine(HelperLinePen, sp1, sp2);
            context.DrawLine(HelperLinePen, sp2, sp3);
            
            var color = SegmentColors[s % SegmentColors.Length];
            var curvePen = new Pen(new SolidColorBrush(color), 2.5);

            var prev = WorldToScreen(seg.Evaluate(0f));
            for (var i = 1; i <= stepsPerSegment; i++)
            {
                float t = i / (float)stepsPerSegment;
                var curr = WorldToScreen(seg.Evaluate(t));
                context.DrawLine(curvePen, prev, curr);
                prev = curr;
            }
            
            DrawCross(context, sp1, DivisionCrossPen, CrossSize);
            DrawCross(context, sp2, DivisionCrossPen, CrossSize);
            DrawCross(context, sp0, MidpointCrossPen, CrossSize);
            DrawCross(context, sp3, MidpointCrossPen, CrossSize);
        }
    }

    // -
    
    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;

        var mousePosition = e.GetPosition(this);
        var points = _light.AnimationPath.ControlPoints;

        _selectedPoint = -1;
        double closestDistanceSq = SelectionRadius * SelectionRadius;
        
        for (var i = 0; i < points.Count - 1; i++)
        {
            var screenPoint = WorldToScreen(points[i]);

            double dx = screenPoint.X - mousePosition.X;
            double dy = screenPoint.Y - mousePosition.Y;
            double distanceSq = dx * dx + dy * dy;

            if (distanceSq >= closestDistanceSq) continue;
            
            closestDistanceSq = distanceSq;
            _selectedPoint = i;
        }

        if (_selectedPoint < 0) return;
        
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_selectedPoint < 0) return;

        var points = _light.AnimationPath.ControlPoints;
        var newPosition = ScreenToWorld(e.GetPosition(this));

        newPosition.X = (float)Math.Clamp(newPosition.X, MinX, MaxX);
        newPosition.Y = (float)Math.Clamp(newPosition.Y, MinY, MaxY);
        
        var oldPoint = points[_selectedPoint];
        
        newPosition = new Vector3(newPosition.X, newPosition.Y, oldPoint.Z);

        points[_selectedPoint] = newPosition;
        
        if (_selectedPoint == 0)
            points[^1] = newPosition;

        _onCurveChanged();
        InvalidateVisual();

        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _selectedPoint = -1;
        e.Pointer.Capture(null);

        InvalidateVisual();
        e.Handled = true;
    }
    
    // ---
    
    private Point WorldToScreen(Vector3 position)
    {
        double rangeX = Math.Max(MaxX - MinX, 0.1);
        double rangeY = Math.Max(MaxY - MinY, 0.1);

        double availableWidth = Math.Max(1, Bounds.Width - 2 * Padding);
        double availableHeight = Math.Max(1, Bounds.Height - 2 * Padding);

        double scale = Math.Min(availableWidth / rangeX, availableHeight / rangeY);

        const double centerX = (MinX + MaxX) / 2;
        const double centerY = (MinY + MaxY) / 2;

        return new Point(
            Bounds.Width / 2 + (position.X - centerX) * scale,
            Bounds.Height / 2 - (position.Y - centerY) * scale
        );
    }

    private Vector3 ScreenToWorld(Point position)
    {
        double rangeX = Math.Max(MaxX - MinX, 0.1);
        double rangeY = Math.Max(MaxY - MinY, 0.1);

        double availableWidth = Math.Max(1, Bounds.Width - 2 * Padding);
        double availableHeight = Math.Max(1, Bounds.Height - 2 * Padding);

        double scale = Math.Min(availableWidth / rangeX, availableHeight / rangeY);

        const double centerX = (MinX + MaxX) / 2;
        const double centerY = (MinY + MaxY) / 2;

        var x = (float)(centerX + (position.X - Bounds.Width / 2) / scale);
        var y = (float)(centerY - (position.Y - Bounds.Height / 2) / scale);

        return new Vector3(x, y, 0);
    }
    
    private static void DrawCross(DrawingContext context, Point center, Pen pen, double size)
    {
        context.DrawLine(
            pen,
            new Point(center.X - size, center.Y - size),
            new Point(center.X + size, center.Y + size)
        );
        context.DrawLine(
            pen,
            new Point(center.X - size, center.Y + size),
            new Point(center.X + size, center.Y - size)
        );
    }
}