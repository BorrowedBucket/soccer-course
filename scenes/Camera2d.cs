using Godot;
using System;
using Game.Balls;
using Game.Characters;

namespace Game.Cameras;

public partial class Camera2d : Camera2D
{
    [Export] private Ball ball;

    private const float Distance = 100.0f;
    private const int SmoothingBallCarried = 2;
    private const int SmoothingBallDefault = 8;

    public override void _Process(double delta)
    {
        if (ball.Carrier is { } carrier)
        {
            Position = carrier.Position + carrier.Heading * Distance;
            PositionSmoothingSpeed = SmoothingBallCarried;
        }
        else
        {
            Position = ball.Position;
            PositionSmoothingSpeed = SmoothingBallDefault;
        }
    }
}
