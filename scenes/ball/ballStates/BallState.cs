using Game.Characters;
using Godot;

namespace Game.Balls.States;

public partial class BallState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Ball.State nextState);

    protected Ball ball;
    protected Area2D playerDetectionArea;
    protected Player carrier;
    protected AnimationPlayer animationPlayer;
    
    public void Setup(Ball contextBall, Area2D contextPlayerDetectionArea, Player contextCarrier, AnimationPlayer contextAnimationPlayer)
    {
        ball = contextBall;
        playerDetectionArea = contextPlayerDetectionArea;
        carrier = contextCarrier;
        animationPlayer = contextAnimationPlayer;
    }
}
