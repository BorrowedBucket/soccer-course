using Godot;
using System;
using Game.Balls;

namespace Game.Goals;

public partial class Goal : Node2D
{
    private Area2D backNetArea;

    public override void _Ready()
    {
        backNetArea = GetNode<Area2D>("%BackNetArea");

        backNetArea.BodyEntered += OnBallEnteredBackNet;
    }

    public override void _ExitTree()
    {
        backNetArea.BodyEntered -= OnBallEnteredBackNet;
    }

    private void OnBallEnteredBackNet(Node2D body)
    {
        if (body is Ball ball)
        {
            ball.StopInNet();
        }
    }
}
