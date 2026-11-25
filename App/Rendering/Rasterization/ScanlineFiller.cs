using System;
using App.Rendering.Geometry;
using App.Rendering.Shading;
using Core.Model;

namespace App.Rendering.Rasterization;

public class ScanlineFiller(FrameBuffer frameBuffer, ZBuffer depthBuffer)
{
    public void FillSpan(
        int y, float leftX, float rightX,
        ScreenVertex a, ScreenVertex b, ScreenVertex c,
        Material material, Light light,
        SceneSettings settings, RenderTile tile)
    {
        float deltaX = rightX - leftX;

        if (deltaX < 1e-6f)
            return;

        var lightPositions = light.GetPositions(light.AnimationProgress);

        int startX = Math.Max(tile.X, (int)MathF.Ceiling(leftX - 0.5f));
        int endX = Math.Min(tile.X + tile.Width, (int)MathF.Ceiling(rightX - 0.5f));

        for (int x = startX; x < endX; x++)
        {
            float px = x + 0.5f;
            float py = y + 0.5f;

            (float w0, float w1, float w2) = CalculateBarycentric(px, py, a, b, c);

            float z = w0 * a.Z + w1 * b.Z + w2 * c.Z;

            if (!depthBuffer.TrySetDepth(x, y, z))
                continue;

            float u = w0 * a.U + w1 * b.U + w2 * c.U;
            float v = w0 * a.V + w1 * b.V + w2 * c.V;

            var position = w0 * a.WorldPosition + w1 * b.WorldPosition + w2 * c.WorldPosition;
            var normal = w0 * a.Normal + w1 * b.Normal + w2 * c.Normal;

            var tangentU = w0 * a.TangentU + w1 * b.TangentU + w2 * c.TangentU;
            var tangentV = w0 * a.TangentV + w1 * b.TangentV + w2 * c.TangentV;

            var pixel = new PixelAttributes(u, v, position, normal, tangentU, tangentV);

            var color = PixelShader.Shade(pixel, material, light, settings, lightPositions);
            frameBuffer.SetPixel(x, y, color);
        }
    }
    
    private static (float alpha, float beta, float gamma) CalculateBarycentric(
        float px, float py, 
        ScreenVertex a, ScreenVertex b, ScreenVertex c)
    {
        float denominator = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y);

        float alpha = ((b.Y - c.Y) * (px - c.X) + (c.X - b.X) * (py - c.Y)) / denominator;
        float beta = ((c.Y - a.Y) * (px - c.X) + (a.X - c.X) * (py - c.Y)) / denominator;
        float gamma = 1f - alpha - beta;

        return (alpha, beta, gamma);
    }
}