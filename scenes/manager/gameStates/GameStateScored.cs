using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateScored : GameState
{
    private Timer celebrationTimer;
    
    private const float CelebrationDurationSeconds = 3f;
    
    public override void _EnterTree()
    {
        gameManager.AddGoalAgainst(stateData.ConcedingTeam);
        
        GameEvents.RaiseScoreUpdated();
        
        celebrationTimer = new Timer();
        celebrationTimer.WaitTime = CelebrationDurationSeconds;
        celebrationTimer.OneShot = true;
        celebrationTimer.Autostart = true;
        celebrationTimer.Timeout += OnCelebrationTimerTimeout;
        AddChild(celebrationTimer);
    }

    private void OnCelebrationTimerTimeout()
    {
        TransitionState(GameManager.State.Reset, stateData);
    }
}
