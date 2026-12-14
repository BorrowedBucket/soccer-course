using Godot;
using System;
using Game.Balls;

namespace Game.Goals;

public partial class Goal : Node2D
{
    private Area2D backNetArea;
    private Node2D targets;
    
    public Vector2 TargetCenterPosition =>
        targets.GetChild<Node2D>(targets.GetChildCount() / 2).GlobalPosition;

    public override void _Ready()
    {
        backNetArea = GetNode<Area2D>("%BackNetArea");
        targets = GetNode<Node2D>("%Targets");

        backNetArea.BodyEntered += OnBallEnteredBackNet;
    }

    public override void _ExitTree()
    {
        backNetArea.BodyEntered -= OnBallEnteredBackNet;
    }

    public Vector2 GetRandomPosition()
    {
        var index = Random.Shared.Next(targets.GetChildCount());
        return targets.GetChild<Node2D>(index).GlobalPosition;
    }

    private void OnBallEnteredBackNet(Node2D body)
    {
        if (body is Ball ball)
        {
            ball.StopInNet();
        }
    }
}
