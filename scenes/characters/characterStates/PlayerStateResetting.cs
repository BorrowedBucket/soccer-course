using Godot;
using System;
using System.Collections.Generic;
using Game.Managers;

namespace Game.Characters.States;

public partial class PlayerStateResetting : PlayerState
{
    private bool hasArrivedAtResetPosition;
    
    public override void _EnterTree()
    {
        GameEvents.KickOffStarted += OnKickOffStarted;
    }
    
    public override void _ExitTree()
    {
        GameEvents.KickOffStarted -= OnKickOffStarted;
    }

    public override void _Process(double delta)
    {
        if (!hasArrivedAtResetPosition)
        {
            var direction = player.Position.DirectionTo(stateData.ResetPosition);
            if (player.Position.DistanceSquaredTo(stateData.ResetPosition) < 2.0f)
            {
                hasArrivedAtResetPosition = true;
                player.Velocity = Vector2.Zero;
                player.FaceTowardsTargetGoal();
                
                GameEvents.RaisePlayerArrivedAtResetPosition(player);
            }
            else
            {
                player.Velocity = direction * player.Speed;
            }
            player.SetMovementAnimation();
            player.SetHeading();
            
        }
    }

    private void OnKickOffStarted()
    {
        TransitionState(Player.State.Moving);
    }
}
