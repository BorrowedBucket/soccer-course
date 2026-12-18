using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateCelebrating : PlayerState
{
    private const float CelebratingHeight = 2.0f;
    private const float AirFriction = 35.0f;
    
    public override void _EnterTree()
    {
        Celebrate();
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (player.Height == 0)
        {
            Celebrate();
        }
        
        player.Velocity = player.Velocity.MoveToward(Vector2.Zero, AirFriction * (float)delta);
    }
    
    private void Celebrate()
    {
        animationPlayer.Play("celebrate");
        player.HeightVelocity = CelebratingHeight;
    }
}
