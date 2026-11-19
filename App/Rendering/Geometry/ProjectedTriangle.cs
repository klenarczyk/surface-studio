namespace App.Rendering.Geometry;

public readonly record struct ProjectedTriangle(
    ScreenVertex A,
    ScreenVertex B,
    ScreenVertex C
);