using System.Numerics;

namespace App.Rendering.Geometry;

public readonly record struct ScreenVertex(
    float X, float Y, float Z,
    float U = 0f, float V = 0f,
    Vector3 WorldPosition = default,
    Vector3 Normal = default,
    Vector3 TangentU = default,
    Vector3 TangentV = default
);