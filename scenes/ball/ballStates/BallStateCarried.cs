using Godot;

namespace Game.Ball.States;

public partial class BallStateCarried : BallState
{
    public override void _EnterTree()
    {
        System.Diagnostics.Debug.Assert(
        ball.carrier != null,
        "The ball entered Carried without a carrier.");
    }

    public override void _Process(double delta)
    {
        ball.Position = ball.carrier.Position;
    }
}
