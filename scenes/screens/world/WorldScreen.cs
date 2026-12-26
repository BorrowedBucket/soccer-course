using Godot;
using System;
using Game.Characters;
using Game.Managers;

namespace Game.Screens;

public partial class WorldScreen : Screen
{
    private Timer gameOverTimer;
    
    public override void _EnterTree()
    {
        base._EnterTree();
        GameManager.Instance.StartGame();
        GameEvents.GameOver += OnGameOver;
    }

    public override void _ExitTree()
    {
        gameOverTimer.Timeout -= OnGameOverTimerTimeout;
        GameEvents.GameOver -= OnGameOver;
    }
    
    public override void _Ready()
    {
        gameOverTimer = GetNode<Timer>("%GameOverTimer");
        gameOverTimer.Timeout += OnGameOverTimerTimeout;
    }
    
    private void OnGameOver(Player.Country obj)
    {
        gameOverTimer.Start();
    }

    private void OnGameOverTimerTimeout()
    {
        if (ScreenData.Tournament != null && GameManager.Instance.CurrentMatch.Winner == GameManager.Instance.P1Country)
        {
            ScreenData.Tournament.AdvanceToNextStage();
            TransitionScreen(SoccerGame.ScreenState.TournamentSelection, ScreenData);
        }
        else
        {
            TransitionScreen(SoccerGame.ScreenState.MainMenu);
        }
    }
}
