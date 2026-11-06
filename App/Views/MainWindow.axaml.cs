using System;
using System.IO;
using App.Services;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Core.Algorithms;
using Core.Model;

namespace App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        InitializeScene();
    }
    
    // ---

    private void InitializeScene()
    {
        try
        {
            ErrorPanel.IsVisible = false;
            Canvas.IsVisible = true;
            
            var scene = new Scene();
            string filePath = Path.Combine(AppContext.BaseDirectory, "Assets", "surfaces.txt");

            var surfaces = SurfaceLoader.Load(
                filePath,
                scene.Settings.TriangulationResolution
            );

            scene.Surfaces.AddRange(surfaces);

            ResolutionSlider.Value = Canvas.Scene?.Settings.TriangulationResolution ?? 10;
            
            Canvas.Scene = scene;
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            Canvas.IsVisible = false;
        
            ErrorMessage.Text = ex.Message;
            ErrorPanel.IsVisible = true;
            
            SurfaceCountText.Text = "Surfaces: -";
            TriangleCountText.Text = "Triangles: -";
        }
    }

    private void UpdateStatusBar()
    {
        SurfaceCountText.Text = $"Surfaces: {Canvas.SurfaceCount}";
        TriangleCountText.Text = $"Triangles: {Canvas.TriangleCount}";
    }

    private void OnDisplaySettingChanged(object? sender, RoutedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        var settings = Canvas.Scene.Settings;

        settings.ShowBezierPolygons = ShowBezierPolygonsCheck.IsChecked == true;
        settings.ShowTriangleMesh = ShowTriangleMeshCheck.IsChecked == true;
        settings.ShowFilledTriangles = ShowFilledTrianglesCheck.IsChecked == true;
        
        Canvas.InvalidateVisual();
    }

    private void OnResolutionChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        var resolution = (int)Math.Round(e.NewValue);
        ResolutionValueText.Text = resolution.ToString();

        var scene = Canvas.Scene;
        if (scene is null)
            return;
        
        scene.Settings.TriangulationResolution = resolution;

        foreach (var surface in scene.Surfaces)
            surface.Mesh = SurfaceTriangulator.Triangulate(surface.Surface, resolution);
        
        RotationController.UpdateTransformedVertices(scene);
        
        Canvas.InvalidateVisual();
        UpdateStatusBar();
    }
}