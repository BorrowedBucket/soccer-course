using Godot;
using System;
using Game.Characters.States;
using Game.Sounds;

namespace Game.Characters.States;

public partial class PlayerStateHurt : PlayerState
{
    private const float HurtDuration = 1.0f;
    private const float AirFriction = 35.0f;
    private const float HurtHeightVelocity = 2.0f;
    private const float BallTumbleVelocity = 100.0f;
    
    private Timer hurtTimer;
    
    public override void _EnterTree()
    {
        animationPlayer.Play("hurt");
        player.HeightVelocity = HurtHeightVelocity;
        
        if (ball.Carrier == player)
        {
            ball.Tumble(stateData.HurtDirection * BallTumbleVelocity);
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Hurt);
            GameEvents.RaiseImpactReceived(player.Position, false);
            
        }
        
        hurtTimer = new Timer();
        hurtTimer.WaitTime = HurtDuration;
        hurtTimer.OneShot = true;
        hurtTimer.Timeout += OnHurtTimerTimeout;
        
        AddChild(hurtTimer);
        hurtTimer.Start();
    }

    public override void _PhysicsProcess(double delta)
    {
        player.Velocity = player.Velocity.MoveToward(Vector2.Zero, AirFriction * (float)delta);
    }

    private void OnHurtTimerTimeout()
    {
        TransitionState(Player.State.Recovering);
    }
}
