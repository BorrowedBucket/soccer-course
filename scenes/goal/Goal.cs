using Godot;
using System;
using Game.Balls;
using Game.Characters;
using Game.Sounds;

namespace Game.Goals;

public partial class Goal : Node2D
{
    public Area2D ScoringArea { get; private set; }
    private Node2D targets;
    private Area2D backNetArea;

    private Player.Country country;
    
    public void Initialize(Player.Country contextCountry) => country = contextCountry;
    
    public Vector2 GetTopPosition =>
        targets.GetChild<Node2D>(0).GlobalPosition;
    public Vector2 GetCenterPosition =>
        targets.GetChild<Node2D>(targets.GetChildCount() / 2).GlobalPosition;
    public Vector2 GetBottomPosition =>
        targets.GetChild<Node2D>(targets.GetChildCount() - 1).GlobalPosition;

    public override void _Ready()
    {
        backNetArea = GetNode<Area2D>("%BackNetArea");
        targets = GetNode<Node2D>("%Targets");
        ScoringArea = GetNode<Area2D>("%ScoringArea");

        backNetArea.BodyEntered += OnBallEnteredBackNet;
        ScoringArea.BodyEntered += OnBallEnteredScoringArea;
    }

    public override void _ExitTree()
    {
        backNetArea.BodyEntered -= OnBallEnteredBackNet;
        ScoringArea.BodyEntered -= OnBallEnteredScoringArea;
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
    
    private void OnBallEnteredScoringArea(Node2D body)
    {
        if (body is Ball ball)
        {
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Whistle);
            GameEvents.RaiseGoalScored(country);
        }
    }
}
