using Godot;
using System;
using System.Linq;
using Game.Balls.States;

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

        Player FindTeammateInView() =>
            teammateDetectionArea.GetOverlappingBodies()
                .OfType<Player>()
                .Where(p => p != player)
                .OrderBy(p => p.Position.DistanceSquaredTo(player.Position))
                .FirstOrDefault();
        
        GD.Print(passTarget);

        var target = new Vector2(10, 10);
        ball.Pass(target);
        
        TransitionState(Player.State.Moving);
    }
    
}
