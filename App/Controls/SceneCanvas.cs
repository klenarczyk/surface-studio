using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Core.Algorithms;
using Core.Model;

namespace App.Controls;

public sealed class SceneCanvas : Control
{
    private const float Sensitivity = 0.01f;
    private static readonly Brush BackgroundBrush = new SolidColorBrush(Color.Parse("#F0F2F5"));
    
    public Scene? Scene { get; set { field = value; InvalidateVisual(); } }

    public int SurfaceCount => Scene?.Surfaces.Count ?? 0;
    public int TriangleCount => Scene?.Surfaces.Sum(s => s.Mesh.TriangleCount) ?? 0;

    private Point _lastMousePosition;
    private bool _isDragging;

    public SceneCanvas()
    {
        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.FillRectangle(BackgroundBrush, Bounds);
        
        if (Bounds.Width <= 0 || Bounds.Height <= 0)
            return;
        
        if (Scene is null || !Scene.Settings.ShowTriangleMesh)
            return;
        
        var triangles = new List<(Vector3 A, Vector3 B, Vector3 C)>();

        float minX = float.PositiveInfinity;
        float minY = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;
        float maxY = float.NegativeInfinity;

        foreach (var surfaceObject in Scene.Surfaces)
        foreach (var triangle in surfaceObject.Mesh.Triangles)
        {
            var a = triangle.A.Transformed.Position;
            var b = triangle.B.Transformed.Position;
            var c = triangle.C.Transformed.Position;

            triangles.Add((a, b, c));

            IncludePoint(a);
            IncludePoint(b);
            IncludePoint(c);
        }

        if (triangles.Count == 0)
            return;

        float sceneWidth = maxX - minX;
        float sceneHeight = maxY - minY;
        
        sceneWidth = MathF.Max(sceneWidth, 0.0001f);
        sceneHeight = MathF.Max(sceneHeight, 0.0001f);

        const double margin = 20.0;

        double availableWidth = Math.Max(1, Bounds.Width - margin * 2);
        double availableHeight = Math.Max(1, Bounds.Height - margin * 2);
        
        double scale = Math.Min(
            availableWidth / sceneWidth,
            availableHeight / sceneHeight
        );

        double centerX = (minX + maxX) * 0.5;
        double centerY = (minY + maxY) * 0.5;

        var pen = new Pen(Brushes.Black);

        foreach (var triangle in triangles)
        {
            var a = Project(triangle.A);
            var b = Project(triangle.B);
            var c = Project(triangle.C);

            context.DrawLine(pen, a, b);
            context.DrawLine(pen, b, c);
            context.DrawLine(pen, c, a);
        }

        return;

        void IncludePoint(Vector3 point)
        {
            minX = MathF.Min(minX, point.X);
            minY = MathF.Min(minY, point.Y);
            maxX = MathF.Max(maxX, point.X);
            maxY = MathF.Max(maxY, point.Y);
        }
        
        Point Project(Vector3 point)
        {
            double x = Bounds.Width * 0.5 + (point.X - centerX) * scale;
            double y = Bounds.Height * 0.5 - (point.Y - centerY) * scale;

            return new Point(x, y);
        }
    }
    
    // ---
    
    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        
        _isDragging = true;
        _lastMousePosition = e.GetPosition(this);
        
        e.Pointer.Capture(this);
        e.Handled = true;
    }
    
    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isDragging || Scene is null)
            return;
        
        var currentPosition = e.GetPosition(this);

        float deltaX = (float)(currentPosition.X - _lastMousePosition.X) * Sensitivity;
        float deltaY = (float)(currentPosition.Y - _lastMousePosition.Y) * Sensitivity;

        _lastMousePosition = currentPosition;

        RotationController.Rotate(Scene, deltaX, deltaY);
        
        InvalidateVisual();
        e.Handled = true;
    }
    
    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isDragging = false;
        e.Pointer.Capture(null);
        e.Handled = true;
    }
}