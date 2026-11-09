using System.Numerics;

namespace App.Rendering.Rasterization;

public readonly record struct PixelAttributes(
    float U, float V, 
    Vector3 WorldPosition, 
    Vector3 Normal, 
    Vector3 TangentU, Vector3 TangentV
);