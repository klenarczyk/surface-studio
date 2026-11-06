using System.Numerics;

namespace App.Rendering;

public readonly record struct ScreenVertex(
    float X, float Y, float Z,
    Vector3 WorldPosition = default,
    Vector3 Normal = default
);