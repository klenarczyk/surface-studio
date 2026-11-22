using System;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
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
        
        const int samples = 64;

        var previous = WorldToScreen(_light.AnimationPath.Evaluate(0f));

        for (var i = 1; i <= samples; i++)
        {
            float t = (float)i / samples;
            var current = WorldToScreen(_light.AnimationPath.Evaluate(t));

            context.DrawLine(CurvePen, previous, current);
            previous = current;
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
        
        var lightPosition = WorldToScreen(_light.Position);

        context.DrawEllipse(
            Brushes.Orange,
            LightPen,
            lightPosition,
            7, 7
        );
    }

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
}