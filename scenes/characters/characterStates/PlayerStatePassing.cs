using Godot;
using System;
using System.Linq;
using Game.Balls.States;
using Game.Sounds;

namespace Game.Characters.States;

public partial class PlayerStatePassing : PlayerState
{
    public override void _EnterTree()
    {
        animationPlayer.Play("kick");
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Pass);
        player.Velocity = Vector2.Zero;
    }

    public override void OnAnimationComplete()
    {
        var passTarget = stateData?.PassTarget;
        passTarget ??= FindTeammateInView();
        var destination = passTarget != null
            ? passTarget.Position + passTarget.Velocity
            : ball.Position + player.Heading * player.Speed;
        ball.Pass(destination);
        
        TransitionState(Player.State.Moving);
    }
    
    private Player FindTeammateInView() =>
        teammateDetectionArea.GetOverlappingBodies()
            .OfType<Player>()
            .Where(p => p != player && player.PlayerCountry == p.PlayerCountry)
            .OrderBy(p => p.Position.DistanceSquaredTo(player.Position))
            .FirstOrDefault();
}
