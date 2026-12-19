using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateMourning : PlayerState
{
    public override void _EnterTree()
    {
        animationPlayer.Play("mourn");
        player.Velocity = Vector2.Zero;
        
        GameEvents.TeamReset += OnTeamReset;
    }
    
    public override void _ExitTree()
    {
        GameEvents.TeamReset -= OnTeamReset;
    }

    private void OnTeamReset()
    {
        var resetData = new PlayerStateData.Builder()
            .WithResetPosition(player.KickOffPosition)
            .Build();
        TransitionState(Player.State.Resetting, resetData);
    }
}
