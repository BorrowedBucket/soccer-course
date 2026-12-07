using Godot;
using Game.Characters;

namespace Game.Balls.States;

public partial class BallStateFreeform : BallState
{
    private const float AirFriction = 35.0f;
    private const float GroundFriction = 250.0f;
    private const float Bounciness = 0.8f;
    
    public override void _EnterTree()
    {
        playerDetectionArea.BodyEntered += OnBodyEntered;
    }

    public override void _ExitTree()
    {
        playerDetectionArea.BodyEntered -= OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        SetBallAnimationFromVelocity();
        var friction = ball.Height > 0 ? AirFriction : GroundFriction;
        ball.Velocity = ball.Velocity.MoveToward(Vector2.Zero, friction * (float)delta);
        ProcessGravity((float)delta, Bounciness);
        SetSpriteHeight();
        ball.MoveAndCollide(ball.Velocity * (float)delta);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            ball.Carrier = player;
            EmitSignalStateTransitionRequested(Ball.State.Carried);
        }
    }
}
