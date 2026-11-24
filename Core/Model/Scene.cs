using System.Numerics;

namespace Core.Model;

public sealed class Scene
{
    public List<SurfaceObject> Surfaces { get; } = [];

    public Quaternion Rotation { get; set; } = Quaternion.Identity;

    public Light Light { get; set; } = new();

    public SceneSettings Settings { get; set; } = new();
}

public class SceneSettings
{
    public int TriangulationResolution { get; set; } = 10;

    public bool ShowBezierPolygons { get; set; } = true;
    public bool ShowTriangleMesh { get; set; } = true;
    public bool ShowFilledTriangles { get; set; } = true;

    public bool ShowLightPath { get; set; }
    
    public float Diffuse { get; set; } = 0.7f;
    public float Specular { get; set; } = 0.3f;
    public float Shininess { get; set; } = 32f;
}