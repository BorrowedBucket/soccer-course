using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateMourning : PlayerState
{
    public override void _EnterTree()
    {
        animationPlayer.Play("mourn");
        player.Velocity = Vector2.Zero;
    }
}
