using System;
using System.Numerics;
using App.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Core.Algorithms;
using Core.Model;

namespace App.Views;

public partial class LightPathEditorWindow : Window
{
    private readonly Light? _light;
    private readonly LightAnimationController? _animation;
    private readonly LightPathEditorCanvas? _editorCanvas;

    private readonly Vector3[] _initialPoints = [];

    public event Action? PathChanged;

    public LightPathEditorWindow()
    {
        InitializeComponent();
    }
    
    public LightPathEditorWindow(Light light, LightAnimationController animation) : this()
    {
        _light = light;
        _animation = animation;

        _initialPoints = [.. light.AnimationPath.ControlPoints];
        _editorCanvas = new LightPathEditorCanvas(_light, OnCurveChanged);

        EditorHost.Content = _editorCanvas;
    }

    public void RefreshLightPosition()
    {
        _editorCanvas?.InvalidateVisual();
    }
    
    // ---
    
    private void OnUseBSplineChanged(object? sender, RoutedEventArgs e)
    {
        if (_light is null || _editorCanvas is null) return;

        bool useBSpline = UseBSplineCheck.IsChecked == true;
        _light.AnimationPath.UseBSpline = useBSpline;

        _animation?.RefreshPosition(_light);
        _editorCanvas.InvalidateVisual();
        PathChanged?.Invoke();
    }
    
    private void OnCurveChanged()
    {
        if (_light is null || _animation is null) return;
        
        _animation.RefreshPosition(_light);
        PathChanged?.Invoke();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        if (_light is null || _animation is null || _editorCanvas is null) return;
        
        var points = _light.AnimationPath.ControlPoints;

        points.Clear();
        points.AddRange(_initialPoints);

        _animation.RefreshPosition(_light);
        _editorCanvas.InvalidateVisual();
        PathChanged?.Invoke();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}