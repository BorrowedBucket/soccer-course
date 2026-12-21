using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateCelebrating : PlayerState
{
    private const float CelebratingHeight = 2.0f;
    private const float AirFriction = 60.0f;
    
    private float CelebrationDelay = GD.RandRange(200, 500);
    private ulong timeSinceCelebrationStart = Time.GetTicksMsec();
    
    public override void _EnterTree()
    {
        GameEvents.TeamReset += OnTeamReset;
    }
    
    public override void _ExitTree()
    {
        GameEvents.TeamReset -= OnTeamReset;
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (player.Height == 0 && Time.GetTicksMsec() - timeSinceCelebrationStart > CelebrationDelay)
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
    
    private void OnTeamReset()
    {
        var resetData = new PlayerStateData.Builder()
            .WithResetPosition(player.SpawnPosition)
            .Build();
        TransitionState(Player.State.Resetting, resetData);
    }
}
