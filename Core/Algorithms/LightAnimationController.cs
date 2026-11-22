using System.Numerics;
using Core.Model;

namespace Core.Algorithms;

public class LightAnimationController
{
    private const float Speed = 0.1f;
    private float _progress;

    public void Update(float deltaTime, Light light)
    {
        if (!light.IsAnimating) return;
        
        _progress += Speed * deltaTime;
        _progress %= 1f;

        UpdatePosition(light);
    }

    public void RefreshPosition(Light light)
    {
        UpdatePosition(light);
    }
    
    public void ResetProgress(Light light)
    {
        _progress = 0f;
        UpdatePosition(light);
    }

    // -
    
    private void UpdatePosition(Light light)
    {
        var position = light.AnimationPath.Evaluate(_progress);
        light.Position = position with { Z = light.Height };
    }
}