using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using App.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Core.Algorithms;
using Core.Model;
using Core.Textures;

namespace App.Views;

public partial class MainWindow : Window
{
    private SurfaceObject? _selectedSurface;
    private bool _isUpdatingMaterialControls;
    
    private readonly LightAnimationController _lightAnimation = new();
    private LightPathEditorWindow? _lightPathEditor;
    
    private readonly Stopwatch _stopwatch = new();
    private readonly DispatcherTimer _animationTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(16)
    };
    
    public MainWindow()
    {
        InitializeComponent();
        InitializeScene();

        Closed += (_, _) =>
        {
            _animationTimer.Stop();
            _stopwatch.Stop();
        };
    }
    
    // ---

    private void InitializeScene()
    {
        try
        {
            ErrorPanel.IsVisible = false;
            Canvas.IsVisible = true;
            
            var scene = new Scene();
            
            string surfacesPath = Path.Combine(AppContext.BaseDirectory, "Assets", "surfaces.txt");
            
            var surfaces = SurfaceLoader.Load(
                surfacesPath,
                scene.Settings.TriangulationResolution
            );

            scene.Surfaces.AddRange(surfaces);
            
            Canvas.Scene = scene;

            ResolutionSlider.Value = Canvas.Scene?.Settings.TriangulationResolution ?? 10;
            
            var surfaceOptions = Canvas.Scene?.Surfaces
                .Select((surface, index) => new SurfaceOption(surface, $"Surface {index + 1}"))
                .ToList();
            
            SurfaceSelector.DisplayMemberBinding = new Avalonia.Data.Binding(nameof(SurfaceOption.Label));
            SurfaceSelector.ItemsSource = surfaceOptions;
            SurfaceSelector.SelectedIndex = surfaceOptions?.Count > 0 ? 0 : -1;
            
            _lightAnimation.ResetProgress(scene.Light);
            
            _stopwatch.Restart();
            _animationTimer.Tick += OnAnimationTick;
            _animationTimer.Start();
            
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

    // - Display -
    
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

    // - Lighting -
    
    private void OnLightCountChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        var count = (int)Math.Round(LightCountSlider.Value);
        LightCountValueText.Text = count.ToString();

        Canvas.Scene.Light.LightCount = count;
        _lightAnimation.RefreshPosition(Canvas.Scene.Light);
        Canvas.InvalidateVisual();
        _lightPathEditor?.RefreshLightPosition();
    }
    
    private void OnLightTypeChanged(object? sender, RoutedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        if (InfinityLightRadio.IsChecked == true)
            Canvas.Scene.Light.Type = LightType.Infinity;
        else if (ReflectorLightRadio.IsChecked == true)
            Canvas.Scene.Light.Type = LightType.Reflector;
        else
            Canvas.Scene.Light.Type = LightType.Point;

        Canvas.InvalidateVisual();
        _lightPathEditor?.RefreshLightPosition();
    }

    private void OnReflectorIntensityChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (Canvas?.Scene is null) return;

        var exponent = (float)Math.Round(ReflectorIntensitySlider.Value);
        ReflectorIntensityValueText.Text = exponent.ToString("0");
        Canvas.Scene.Light.ReflectorExponent = exponent;

        Canvas.InvalidateVisual();
    }
    
    private void OnLightingChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        var settings = Canvas.Scene.Settings;
        
        var diffuse = (float)DiffuseSlider.Value;
        var specular = (float)SpecularSlider.Value;
        var shininess = (float)ShininessSlider.Value;
        
        DiffuseValueText.Text = diffuse.ToString("F2");
        SpecularValueText.Text = specular.ToString("F2");
        ShininessValueText.Text = ((int)shininess).ToString();

        settings.Diffuse = diffuse;
        settings.Specular = specular;
        settings.Shininess = shininess;
        
        Canvas.InvalidateVisual();
    }

    private void OnLightColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        var light = Canvas.Scene.Light;
        var color = e.NewColor;

        var colorVector = new Vector3(
            color.R / 255f,
            color.G / 255f,
            color.B / 255f
        );
        
        light.Color = colorVector;
        
        Canvas.InvalidateVisual();
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        if (Canvas.Scene is null || !Canvas.Scene.Light.IsAnimating) return;
        
        var deltaTime = (float)_stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();
        
        _lightAnimation.Update(deltaTime, Canvas.Scene.Light);
        
        Canvas.InvalidateVisual();
        _lightPathEditor?.RefreshLightPosition();
    }
    
    private void OnAnimationToggleClick(object? sender, RoutedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        var light = Canvas.Scene.Light;
        light.IsAnimating = AnimateLightCheck.IsChecked == true;

        if (light.IsAnimating) _stopwatch.Restart();
        else _stopwatch.Stop();
    }
    
    private void OnShowLightPathChanged(object? sender, RoutedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        Canvas.Scene.Settings.ShowLightPath = ShowLightPathCheck.IsChecked == true;
        Canvas.InvalidateVisual();
    }
    
    private void OnEditLightPathClick(object? sender, RoutedEventArgs e)
    {
        if (Canvas.Scene is null) return;

        if (_lightPathEditor is not null)
        {
            _lightPathEditor.Activate();
            return;
        }
        
        _lightPathEditor = new LightPathEditorWindow(
            Canvas.Scene.Light,
            _lightAnimation
        );

        _lightPathEditor.PathChanged += () => Canvas.InvalidateVisual();
        _lightPathEditor.Closed += (_, _) => _lightPathEditor = null;
        _lightPathEditor.Show(this);
    }
    
    private void OnLightHeightChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (Canvas.Scene is null) return;
        
        var light = Canvas.Scene.Light;
        var lightHeight = (float)LightHeightSlider.Value;

        LightHeightValueText.Text = ((int)lightHeight).ToString();
        light.Height = -lightHeight; // Flip to make light source on the same side as the camera
        
        Canvas.InvalidateVisual();
    }
    
    // - Materials -
    
    private void OnSurfaceSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (Canvas is null) return;    
        
        _selectedSurface = (SurfaceSelector.SelectedItem as SurfaceOption)?.Surface;

        if (_selectedSurface is null)
            return;

        UpdateMaterialControls();
    }

    private void OnColorModeChanged(object? sender, RoutedEventArgs e)
    {
        if (_isUpdatingMaterialControls || Canvas.Scene is null || _selectedSurface is null) return;

        var material = _selectedSurface.Material;
        
        material.ColorMode = TextureRadio.IsChecked == true
            ? MaterialColorMode.Texture
            : MaterialColorMode.SolidColor;
        
        Canvas.InvalidateVisual();
    }

    private void OnMaterialColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (_isUpdatingMaterialControls || Canvas.Scene is null || _selectedSurface is null) return;

        var material = _selectedSurface.Material;
        var color = e.NewColor;

        var colorVector = new Vector3(
            color.R / 255f,
            color.G / 255f,
            color.B / 255f
        );
        
        material.Color = colorVector;
        material.ColorMode = MaterialColorMode.SolidColor;
        SolidColorRadio.IsChecked = true;
        
        Canvas.InvalidateVisual();
    }

    private async void OnChooseTextureClick(object? sender, RoutedEventArgs e)
    {
        string textureDirectory = Path.Combine(AppContext.BaseDirectory, "Assets", "Textures");
        
        var options = new FilePickerOpenOptions
        {
            Title = "Choose Texture",
            AllowMultiple = false,
            
            SuggestedStartLocation = Directory.Exists(textureDirectory)
                ? await StorageProvider.TryGetFolderFromPathAsync(textureDirectory)
                :null,
            
            FileTypeFilter =
            [
                new FilePickerFileType("Image files")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.bmp"]
                }
            ]
        };

        var files = await StorageProvider.OpenFilePickerAsync(options);
        if (files.Count == 0) return;

        try
        {
            var file = files[0];
            await using var stream = await file.OpenReadAsync();

            var texture = TextureLoader.Load(stream);

            var scene = Canvas.Scene;
            if (scene is null || _selectedSurface is null) return;

            _selectedSurface.Material.Texture = texture;
            _selectedSurface.Material.ColorMode = MaterialColorMode.Texture;

            _selectedSurface.Material.TextureName = file.Name;
            TextureFileText.Text = file.Name;
            
            TextureRadio.IsChecked = true;
            Canvas.InvalidateVisual();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"Could not load texture: {ex.Message}");
        }
    }
    
    private void OnNormalMappingChanged(object? sender, RoutedEventArgs e)
    {
        if (_isUpdatingMaterialControls || Canvas.Scene is null || _selectedSurface is null) return;

        _selectedSurface.Material.EnableNormalMapping = NormalMappingCheck.IsChecked == true;
        
        Canvas.InvalidateVisual();
    }

    private async void OnChooseNormalMapClick(object? sender, PointerPressedEventArgs e)
    {
        string normalMapDirectory = Path.Combine(AppContext.BaseDirectory, "Assets", "NormalMaps");
        
        var options = new FilePickerOpenOptions
        {
            Title = "Choose Normal Map",
            AllowMultiple = false,
            
            SuggestedStartLocation = Directory.Exists(normalMapDirectory)
                ? await StorageProvider.TryGetFolderFromPathAsync(normalMapDirectory)
                :null,
            
            FileTypeFilter =
            [
                new FilePickerFileType("Image files")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.bmp"]
                }
            ]
        };

        var files = await StorageProvider.OpenFilePickerAsync(options);
        if (files.Count == 0) return;

        try
        {
            var file = files[0];
            await using var stream = await file.OpenReadAsync();

            var texture = TextureLoader.Load(stream);
            var normalMap = new NormalMap(texture);

            var scene = Canvas.Scene;
            if (scene is null || _selectedSurface is null) return;

            _selectedSurface.Material.NormalMap = normalMap;
            _selectedSurface.Material.NormalMapName = file.Name;
            
            NormalMapFileText.Text = file.Name;
            
            NormalMappingCheck.IsChecked = true;
            Canvas.InvalidateVisual();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"Could not load normal map: {ex.Message}");
        }
    }
    
    // - Docs -
    
    private async void OnDocumentationClick(object? sender, RoutedEventArgs e)
    {
        var documentation = new DocumentationWindow();
        await documentation.ShowDialog(this);
    }
    
    // ---
    
    private void UpdateMaterialControls()
    {
        if (_selectedSurface is null) return;
        _isUpdatingMaterialControls = true;
        
        var material = _selectedSurface.Material;
        
        SolidColorRadio.IsChecked = material.ColorMode == MaterialColorMode.SolidColor;
        TextureRadio.IsChecked = material.ColorMode == MaterialColorMode.Texture;
        
        MaterialColorPicker.Color = new Color(
            255,
            (byte)(material.Color.X * 255),
            (byte)(material.Color.Y * 255),
            (byte)(material.Color.Z * 255)
        );
        
        TextureFileText.Text = material.TextureName ?? "Choose...";

        NormalMappingCheck.IsChecked = material.EnableNormalMapping;
        NormalMapFileText.Text = material.NormalMapName ?? "Choose...";
        
        _isUpdatingMaterialControls = false;
    }
    
    private async Task ShowErrorAsync(string message)
    {
        var dialog = new Window
        {
            Title = "Error",
            Width = 350,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(15),
                Spacing = 12,
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap
                    },
                    
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
                    }
                }
            }
        };

        var button = (Button)((StackPanel)dialog.Content!).Children[1];
        button.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(this);
    }

    private sealed record SurfaceOption(SurfaceObject Surface, string Label);
}