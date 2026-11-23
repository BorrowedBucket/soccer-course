using Godot;
using System;
using Game.Characters.States;

namespace Game.Characters.States;

public partial class PlayerStateRecovering : PlayerState
{
    private const float DurationRecovery = 500;
    private ulong timeStartRecovery = Time.GetTicksMsec();

    public override void _EnterTree()
    {
        timeStartRecovery = Time.GetTicksMsec();

        player.Velocity = Vector2.Zero;
        animationPlayer.Play("recover");
    }

    public override void _Process(double delta)
    {
        if (Time.GetTicksMsec() - timeStartRecovery > DurationRecovery)
        {
            EmitSignalStateTransitionRequested(Player.State.Moving);
        }
    }
}
