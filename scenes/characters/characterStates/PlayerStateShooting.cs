using Game.Sounds;
using Godot;

namespace Game.Characters.States;

public partial class PlayerStateShooting : PlayerState
{
    public override void _EnterTree()
    {
        animationPlayer.Play("kick");
    }

    public override void OnAnimationComplete()
    {
        var nextState = player.Scheme == Player.ControlScheme.CPU
            ? Player.State.Recovering
            : Player.State.Moving;
        
        TransitionState(nextState);

        ShootBall();

    }

    private void ShootBall()
    {
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Shoot);
        ball.Shoot(stateData.ShotDirection * stateData.ShotPower);
    }
}
