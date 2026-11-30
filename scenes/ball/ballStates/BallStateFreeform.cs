using Godot;
using Game.Characters;

namespace Game.Balls.States;

public partial class BallStateFreeform : BallState
{
    public override void _EnterTree()
    {
        playerDetectionArea.BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            ball.carrier = player;
            EmitSignalStateTransitionRequested(Ball.State.Carried);
        }
    }
}
