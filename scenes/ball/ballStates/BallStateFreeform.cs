using Godot;
using Game.Characters;

namespace Game.Balls.States;

public partial class BallStateFreeform : BallState
{
    private const float BallControlHeight = 25.0f;
    
    private Timer lockTimer;
    
    // Getters
    public override bool CanAirInteract => true;

    public override void _EnterTree()
    {
        playerDetectionArea.Monitoring = stateData.LockDuration <= 0.0f;
        playerDetectionArea.BodyEntered += OnBodyEntered;

        if (stateData.LockDuration > 0.0f)
        {
            lockTimer = new Timer();
            lockTimer.WaitTime = stateData.LockDuration;
            lockTimer.OneShot = true;
            lockTimer.Autostart = true;
            AddChild(lockTimer);
            lockTimer.Timeout += OnLockTimerTimeout;
        }
    }

    public override void _ExitTree()
    {
        playerDetectionArea.BodyEntered -= OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        SetBallAnimationFromVelocity();
        var friction = ball.Height > 0 ? ball.AirFriction : ball.GroundFriction;
        ball.Velocity = ball.Velocity.MoveToward(Vector2.Zero, friction * (float)delta);
        ProcessGravity((float)delta, ball.Bounciness);
        SetSpriteHeight();
        if (MoveAndBounce((float)delta))
            playerDetectionArea.Monitoring = true; 
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player && player.CanCarryBall && ball.Height <= BallControlHeight)
        {
            ball.Carrier = player;
            player.BallControl();
            TransitionState(Ball.State.Carried);
        }
    }
    
    private void OnLockTimerTimeout()
    {
        playerDetectionArea.Monitoring = true;
    }
}
