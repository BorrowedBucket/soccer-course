using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateReset : GameState
{
    
    public override void _EnterTree()
    {
        GameEvents.RaiseTeamReset();
        
        GameEvents.TeamIsReadyForKickOff += OnTeamIsReadyForKickOff;
    }
    
    public override void _ExitTree()
    {
        GameEvents.TeamIsReadyForKickOff -= OnTeamIsReadyForKickOff;
    }

    private void OnTeamIsReadyForKickOff()
    {
        TransitionState(GameManager.State.KickOff, stateData);
    }
}
