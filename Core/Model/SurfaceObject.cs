using Core.Geometry;

namespace Core.Model;

public class SurfaceObject(BezierSurface surface)
{
    public BezierSurface Surface { get; } = surface;
    
    public Mesh Mesh { get; set; } = new([]);
    
    public Material Material { get; set; } = new();
}