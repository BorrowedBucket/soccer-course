using Game.Characters;
using Godot;

namespace Game.Ball.States;

public partial class BallState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Ball.State ballState);

    protected Ball ball;
    protected Area2D playerDetectionArea;
    protected Player carrier;
    
    public void Setup(Ball contextBall, Area2D contextPlayerDetectionArea)
    {
        ball = contextBall;
        playerDetectionArea = contextPlayerDetectionArea;
    }
}
