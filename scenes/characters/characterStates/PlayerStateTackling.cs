using Godot;

namespace Game.Characters.States;

public partial class PlayerStateTackling : PlayerState
{
    private const float groundFriction = 160;
    private bool isSliding = true;
    
    private Timer slideTimer;

    public override void _EnterTree()
    {
        animationPlayer.Play("tackle");
        tackleDamageEmitterArea.Monitoring = true;
        
        slideTimer = new Timer();
        slideTimer.WaitTime = 0.2;
        slideTimer.OneShot = true;
        slideTimer.Timeout += OnSlideTimerTimeout;
        
        AddChild(slideTimer);
    }
    
    public override void _ExitTree()
    {
        tackleDamageEmitterArea.Monitoring = false;
        slideTimer.Timeout -= OnSlideTimerTimeout;
        slideTimer.QueueFree();
    }

    public override void _PhysicsProcess(double delta)
    {
        var slidingVelocity = player.Velocity;
        slidingVelocity = slidingVelocity.MoveToward(Vector2.Zero, groundFriction * (float)delta);

        if (slidingVelocity == Vector2.Zero && isSliding)
        {
            slideTimer.Start();
            isSliding = false;
        }
        
        player.Velocity = slidingVelocity;
    }

    private void OnSlideTimerTimeout()
    {
        TransitionState(Player.State.Recovering);
    }
}
