using Godot;
using System;
using Game.Characters;

namespace Game.Managers.States;

public partial class GameStateOvertime : GameState
{
    public override void _EnterTree()
    {
        GameEvents.GoalScored += OnGoalScored;
    }

    public override void _ExitTree()
    {
        GameEvents.GoalScored -= OnGoalScored;
    }
    
    private void OnGoalScored(Player.Country concedingTeam)
    {
        gameManager.AddGoalAgainst(concedingTeam);
        TransitionState(GameManager.State.GameOver);
    }
}
