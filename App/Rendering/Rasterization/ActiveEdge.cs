using System;

namespace App.Rendering.Rasterization;

public class ActiveEdge(int indexA, int indexB, float currentX, float stepX)
{
    private int IndexA { get; } = Math.Min(indexA, indexB);
    private int IndexB { get; } = Math.Max(indexA, indexB);

    public float CurrentX { get; set; } = currentX;
    public float StepX { get; } = stepX;

    public bool Connects(int a, int b) => IndexA == Math.Min(a, b) && IndexB == Math.Max(a, b);
}