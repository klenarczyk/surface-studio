using System.Numerics;

namespace Core.Model;

public sealed class Scene
{
    public List<SurfaceObject> Surfaces { get; } = [];
    
    public Matrix4x4 Rotation { get; set; } = Matrix4x4.Identity;

    public Light Light { get; set; } = new();

    public Material Material { get; set; } = new();

    public SceneSettings Settings { get; set; } = new();
}

public sealed class SceneSettings
{
    public int TriangulationResolution { get; set; } = 10;

    public bool ShowBezierPolygons { get; set; } = true;

    public bool ShowTriangleMesh { get; set; } = true;

    public bool ShowFilledTriangles { get; set; } = true;
    
    public bool EnableNormalMapping { get; set; }
}