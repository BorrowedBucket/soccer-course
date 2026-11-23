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
        
        slideTimer = new Timer();
        slideTimer.WaitTime = 0.2;
        slideTimer.OneShot = true;
        slideTimer.Timeout += OnSlideTimerTimeout;
        
        AddChild(slideTimer);
    }

    public override void _Process(double delta)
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
        EmitSignalStateTransitionRequested(Player.State.Recovering);
    }
}
