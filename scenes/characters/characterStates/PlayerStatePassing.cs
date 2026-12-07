using Godot;
using System;
using System.Linq;

namespace Game.Characters.States;

public partial class PlayerStatePassing : PlayerState
{
    public override void _EnterTree()
    {
        animationPlayer.Play("kick");
        player.Velocity = Vector2.Zero;
    }

    public override void OnAnimationComplete()
    {
        var passTarget = FindTeammateInView();
        GD.Print(passTarget);

        Player FindTeammateInView() =>
            teammateDetectionArea.GetOverlappingBodies()
                .OfType<Player>()
                .Where(p => p != player)
                .OrderBy(p => p.Position.DistanceSquaredTo(player.Position))
                .FirstOrDefault();
        
        TransitionState(Player.State.Moving);
    }
    
}
