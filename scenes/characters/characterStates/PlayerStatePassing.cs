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

        var destination = passTarget != null
            ? passTarget.Position + passTarget.Velocity
            : ball.Position + player.Heading * player.Speed;
        ball.Pass(destination);
        
        TransitionState(Player.State.Moving);
    }
    
}
