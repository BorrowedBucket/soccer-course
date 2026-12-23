using Godot;
using System;
using Game.Balls;
using Game.Characters;

namespace Game.Cameras;

public partial class Camera2d : Camera2D
{
    [Export] private Ball ball;
    
    private Timer shakeTimer;

    private const int SmoothingBallCarried = 2;
    private const int SmoothingBallDefault = 8;
    private const float LookAheadDistance = 100.0f;
    private const float ShakeDuration = 0.1f;
    private const float ShakeIntensity = 5.0f;
    
    public override void _Ready()
    {
        AddTimer();
        GameEvents.ImpactReceived += OnImpactReceived;
    }
    
    public override void _ExitTree()
    {
        GameEvents.ImpactReceived -= OnImpactReceived;
    }

    public override void _Process(double delta)
    {
        if (ball.Carrier is { } carrier)
        {
            Position = carrier.Position + carrier.Heading * LookAheadDistance;
            PositionSmoothingSpeed = SmoothingBallCarried;
        }
        else
        {
            Position = ball.Position;
            PositionSmoothingSpeed = SmoothingBallDefault;
        }
        
        if (!shakeTimer.IsStopped())
        {
            var randomOffset = new Vector2(
                (float)GD.RandRange(-ShakeIntensity, ShakeIntensity),
                (float)GD.RandRange(-ShakeIntensity, ShakeIntensity)
            );
            Offset = randomOffset;
        }
        else
        {
            Offset = Vector2.Zero;
        }
    }
    
    private void OnImpactReceived(Vector2 impactPosition, bool isHighImpact)
    {
        if (isHighImpact)
        {
            shakeTimer.Start();
        }
    }

    private void AddTimer()
    {
        shakeTimer = new Timer();
        shakeTimer.WaitTime = ShakeDuration;
        shakeTimer.OneShot = true;
        AddChild(shakeTimer);
    }
}
