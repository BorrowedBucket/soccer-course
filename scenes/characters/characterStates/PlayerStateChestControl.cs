using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateChestControl : PlayerState
{
    private Timer chestControlTimer;

    public override bool CanPass => true;

    public override void _EnterTree()
    {
        animationPlayer.Play("chest_control");
        player.Velocity = Vector2.Zero;

        chestControlTimer = new Timer();
        chestControlTimer.WaitTime = 0.4f;
        chestControlTimer.OneShot = true;
        chestControlTimer.Timeout += OnChestControlTimerTimeout;
        
        AddChild(chestControlTimer);
        chestControlTimer.Start();
    }

    private void OnChestControlTimerTimeout()
    {
        TransitionState(Player.State.Moving);
    }
}
