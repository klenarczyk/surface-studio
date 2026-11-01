using Core.Geometry;

namespace Core.Model;

public sealed class SurfaceObject(BezierSurface surface)
{
    public BezierSurface Surface { get; } = surface;
    
    public Mesh Mesh { get; set; } = new([]);
}