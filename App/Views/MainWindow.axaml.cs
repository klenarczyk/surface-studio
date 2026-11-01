using System;
using System.IO;
using System.Linq;
using App.Services;
using Avalonia.Controls;
using Core.Model;

namespace App.Views;

public partial class MainWindow : Window
{
    public Scene Scene { get; } = new();
    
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
            string filePath = Path.Combine(AppContext.BaseDirectory, "Assets", "surfaces.txt");

            var surfaces = SurfaceLoader.Load(
                filePath,
                Scene.Settings.TriangulationResolution
            );

            Scene.Surfaces.AddRange(surfaces);
            UpdateStatusBar();
        }
        catch (Exception)
        {
            SurfaceCountText.Text = "Surfaces: 0";
            TriangleCountText.Text = "Triangles: 0";
            
            // TODO: Display the error message in the Scene Viewport
        }
    }

    private void UpdateStatusBar()
    {
        SurfaceCountText.Text = $"Surfaces: {Scene.Surfaces.Count}";
        TriangleCountText.Text = $"Triangles: {Scene.Surfaces.Sum(s => s.Mesh.TriangleCount)}";
    }
}