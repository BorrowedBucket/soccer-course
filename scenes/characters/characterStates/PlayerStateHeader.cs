using Godot;
using System;
using Game.Balls;
using Game.Sounds;

namespace Game.Characters.States;

public partial class PlayerStateHeader : PlayerState
{
    private const float BonusPower = 1.3f;
    private const float HeightStart = 0.1f;
    private const float HeightVelocity = 1.5f;
    private const float BallHeightMin = 10.0f;
    private const float BallHeightMax = 30.0f;
    
    public override void _EnterTree()
    {
        animationPlayer.Play("header");
        player.Height = HeightStart;
        player.HeightVelocity = HeightVelocity;

        ballDetectionArea.BodyEntered += OnBallEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (player.Height == 0)
        {
            TransitionState(Player.State.Recovering);
        }
    }

    public override void _ExitTree()
    {
        ballDetectionArea.BodyEntered -= OnBallEntered;
    }

    private void OnBallEntered(Node2D body)
    {
        if (body is not Ball contactBall || !contactBall.CanAirConnect(BallHeightMin, BallHeightMax))
            return;

        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.PowerShot);
        ball.Shoot(player.Velocity.Normalized() * player.Power * BonusPower);
    }
}
