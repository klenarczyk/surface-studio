using System;
using System.IO;
using App.Services;
using Avalonia.Controls;
using Avalonia.Interactivity;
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
}