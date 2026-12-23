using Godot;
using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Managers;
using Game.Utils;

namespace Game.HUD;

public partial class Ui : CanvasLayer
{
    private Label playerLabel;
    private Label scoreLabel;
    private Label timeLabel;
    private TextureRect homeFlagTexture;
    private TextureRect awayFlagTexture;
    private Label goalScorerLabel;
    private Label scoreInfoLabel;
    private AnimationPlayer animationPlayer;

    private TextureRect[] flagTextures;
    
    private string lastBallCarrierName = string.Empty;

    public override void _Ready()
    {
        playerLabel = GetNode<Label>("%PlayerLabel");
        scoreLabel = GetNode<Label>("%ScoreLabel");
        timeLabel = GetNode<Label>("%TimeLabel");
        homeFlagTexture = GetNode<TextureRect>("%HomeFlagTexture");
        awayFlagTexture = GetNode<TextureRect>("%AwayFlagTexture");
        goalScorerLabel = GetNode<Label>("%GoalScorerLabel");
        scoreInfoLabel = GetNode<Label>("%ScoreInfoLabel");
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        
        flagTextures = [homeFlagTexture, awayFlagTexture];
        
        GameEvents.BallPossessed += OnBallPossessed;
        GameEvents.BallReleased += OnBallReleased;
        GameEvents.TeamReset += OnTeamReset;
        GameEvents.ScoreUpdated += OnScoreUpdated;
        GameEvents.GameOver += OnGameOver;
        
        UpdateScore();
        UpdateFlags();
        UpdateClock();
    }

    public override void _ExitTree()
    {
        GameEvents.BallPossessed -= OnBallPossessed;
        GameEvents.BallReleased -= OnBallReleased;
        GameEvents.TeamReset -= OnTeamReset;
        GameEvents.ScoreUpdated -= OnScoreUpdated;
        GameEvents.GameOver -= OnGameOver;
    }

    public override void _Process(double delta)
    {
        UpdateScore();
        UpdateClock();
    }

    private void UpdateScore()
    {
        var game = GameManager.Instance;
        scoreLabel.Text = ScoreHelper.GetScoreText(game.CurrentMatch.HomeScore, game.CurrentMatch.AwayScore);
    }
    
    private void UpdateFlags()
    {
        var game = GameManager.Instance;
        
        homeFlagTexture.Texture = FlagHelper.GetFlagTexture(game.CurrentMatch.HomeTeam);
        awayFlagTexture.Texture = FlagHelper.GetFlagTexture(game.CurrentMatch.AwayTeam);
    }
    
    private void UpdateClock()
    {
        var game = GameManager.Instance;
        
        if (game.TimeLeft <= 0)
        {
            timeLabel.Modulate = new Color(Colors.Red);
        }
        timeLabel.Text = TimeHelpers.GetTimeText(game.TimeLeft);
    }
    
    private void OnBallPossessed(Player obj)
    {
        playerLabel.Text = obj.PlayerFullName;
        lastBallCarrierName = obj.PlayerFullName;
    }
    
    private void OnBallReleased()
    {
        playerLabel.Text = string.Empty;
    }
    
    private void OnScoreUpdated()
    {
        var game = GameManager.Instance;

        UpdateScore();
        
        if (game.IsTimeUp) return;
        
        goalScorerLabel.Text = $"{lastBallCarrierName} SCORED!";
        scoreInfoLabel.Text = ScoreHelper.GetCurrentScoreInfo(
            game.CurrentMatch.HomeScore,
            game.CurrentMatch.AwayScore,
            game.CurrentMatch.HomeTeam,
            game.CurrentMatch.AwayTeam);
        animationPlayer.Play("goal_appear");
        
    }
    
    private void OnTeamReset()
    {
        if (!GameManager.Instance.CurrentMatch.HasAnyoneScored()) return;
        animationPlayer.Play("goal_hide");
    }
    
    private void OnGameOver(Player.Country winningCountry)
    {
        var game = GameManager.Instance;
        
        scoreInfoLabel.Text = ScoreHelper.GetFinalScoreInfo(
            game.CurrentMatch.HomeScore,
            game.CurrentMatch.AwayScore,
            game.CurrentMatch.HomeTeam,
            game.CurrentMatch.AwayTeam);
        animationPlayer.Play("game_over");
    }
}
