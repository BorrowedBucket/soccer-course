using Godot;
using System;
using Game.Balls;
using Game.Sounds;

namespace Game.Characters.States;

public partial class PlayerStateBicycleKick : PlayerState
{
    private const float BonusPower = 2.0f;
    private const float BallHeightMin = 5.0f;
    private const float BallHeightMax = 25.0f;
    
    public override void _EnterTree()
    {
        animationPlayer.Play("bicycle_kick");

        ballDetectionArea.BodyEntered += OnBallEntered;
    }
    
    public override void _ExitTree()
    {
        ballDetectionArea.BodyEntered -= OnBallEntered;
    }
    
    private void OnBallEntered(Node2D body)
    {
        if (body is not Ball contactBall || !contactBall.CanAirConnect(BallHeightMin, BallHeightMax))
            return;

        var destination = player.TargetGoal.GetRandomPosition();
        var direction = ball.Position.DirectionTo(destination);
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.PowerShot);
        ball.Shoot(direction * player.Power * BonusPower);
        
    }

    public override void OnAnimationComplete()
    {
        TransitionState(Player.State.Recovering);
    }
}
