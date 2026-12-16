using Godot;
using Game.Characters;

namespace Game.Balls.States;

public partial class BallStateFreeform : BallState
{
    // Getters
    public override bool CanAirInteract => true;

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
        var friction = ball.Height > 0 ? ball.AirFriction : ball.GroundFriction;
        ball.Velocity = ball.Velocity.MoveToward(Vector2.Zero, friction * (float)delta);
        ProcessGravity((float)delta, ball.Bounciness);
        SetSpriteHeight();
        MoveAndBounce((float)delta);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player && player.CanCarryBall)
        {
            ball.Carrier = player;
            player.BallControl();
            EmitSignalStateTransitionRequested(Ball.State.Carried);
        }
    }
}
