using System.Linq;
using App.Rendering;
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
    
    public Scene? Scene { get; set { field = value; InvalidateVisual(); } }

    public int SurfaceCount => Scene?.Surfaces.Count ?? 0;
    public int TriangleCount => Scene?.Surfaces.Sum(s => s.Mesh.TriangleCount) ?? 0;

    private readonly SceneRenderer _renderer = new();
    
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

        if (Scene is null)
            return;

        var width = (int)Bounds.Width;
        var height = (int)Bounds.Height;

        if (width <= 0 || height <= 0)
            return;
        
        _renderer.Render(Scene, width, height);
        _renderer.Draw(context, Bounds);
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
    
    // ---

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _renderer.Dispose();
    }
}