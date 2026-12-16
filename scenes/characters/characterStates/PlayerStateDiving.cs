using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateDiving : PlayerState
{
    private const float DiveDuration = 0.5f;
    
    private Timer diveTimer;
    
    public override void _EnterTree()
    {
        diveTimer = new Timer();
        diveTimer.OneShot = true;
        diveTimer.WaitTime = DiveDuration;
        diveTimer.Timeout += OnDiveTimerTimeout;
        diveTimer.Autostart = true;
        AddChild(diveTimer);
        
        var targetDivePosition = new Vector2(player.SpawnPosition.X, ball.Position.Y);
        var direction = player.Position.DirectionTo(targetDivePosition);
        
        var animationName = direction.Y < 0 ? "dive_up" : "dive_down";
        animationPlayer.Play(animationName);
        
        var targetVelocity = direction * player.Speed;
        player.Velocity = targetVelocity;
    }

    private void OnDiveTimerTimeout()
    {
        TransitionState(Player.State.Recovering);
    }
}
