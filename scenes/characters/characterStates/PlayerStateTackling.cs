using Godot;

namespace Game.Characters.States;

public partial class PlayerStateTackling : PlayerState
{
    private const float slideFriction = 160f;
    private bool isSliding = true;
    
    private Timer slideTimer;

    public override void _EnterTree()
    {
        animationPlayer.Play("tackle");
        
        slideTimer = new Timer();
        slideTimer.WaitTime = 0.2;
        slideTimer.OneShot = true;
        slideTimer.Timeout += OnSlideTimerTimeout;
        
        AddChild(slideTimer);
    }

    public override void _Process(double delta)
    {
        var slidingVelocity = player.Velocity;
        slidingVelocity = slidingVelocity.MoveToward(Vector2.Zero, slideFriction * (float)delta);

        if (slidingVelocity.IsZeroApprox() && isSliding)
        {
            slidingVelocity = Vector2.Zero;
            slideTimer.Start();
            isSliding = false;
        }
        
        player.Velocity = slidingVelocity;
    }
    
    private void OnSlideTimerTimeout()
    {
        EmitSignalStateTransitionRequested(Player.State.Recovering);
    }
}
