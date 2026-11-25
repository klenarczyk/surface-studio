using System.Numerics;
using Core.Model;

namespace Core.Algorithms;

public class LightAnimationController
{
    private const float Speed = 0.1f;
    
    public void Update(float deltaTime, Light light)
    {
        if (!light.IsAnimating) return;
        
        light.AnimationProgress += Speed * deltaTime;
        light.AnimationProgress %= 1f;

        UpdatePosition(light);
    }

    public void RefreshPosition(Light light)
    {
        UpdatePosition(light);
    }
    
    public void ResetProgress(Light light)
    {
        light.AnimationProgress = 0f;
        UpdatePosition(light);
    }
    
    // -
    
    private void UpdatePosition(Light light)
    {
        var position = light.AnimationPath.Evaluate(light.AnimationProgress);
        light.Position = position with { Z = light.Height };
    }
}