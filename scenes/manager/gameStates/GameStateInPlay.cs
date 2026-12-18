using Godot;
using System;
using Game.Characters;

namespace Game.Managers.States;

public partial class GameStateInPlay : GameState
{
    public override void _EnterTree()
    {
        GameEvents.GoalScored += OnGoalScored;
    }

    public override void _ExitTree()
    {
        GameEvents.GoalScored -= OnGoalScored;
    }

    public override void _Process(double delta)
    {
        gameManager.TickClock((float)delta);

        if (gameManager.TimeLeft <= 0)
        {
            if (gameManager.GetScore(gameManager.HomeTeam) == gameManager.GetScore(gameManager.AwayTeam))
            {
                TransitionState(GameManager.State.Overtime);
            }
            else
            {
                TransitionState(GameManager.State.GameOver);
            }
        }
    }
    
    private void OnGoalScored(Player.Country obj)
    {
        var data = new GameStateData.Builder()
            .WithConcedingTeam(obj)
            .Build();
        TransitionState(GameManager.State.Scored, data);
    }
}
