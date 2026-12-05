using Game.Characters;
using Godot;

namespace Game.Balls.States;

public partial class BallState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Ball.State nextState);

    protected Ball ball { get; private set; }
    protected Area2D playerDetectionArea { get; private set; }
    protected Player carrier { get; private set; }
    protected AnimationPlayer animationPlayer { get; private set; }
    protected Sprite2D ballSprite { get; private set; }
    
    public void Setup(Ball contextBall,
        Area2D contextPlayerDetectionArea,
        Player contextCarrier,
        AnimationPlayer contextAnimationPlayer,
        Sprite2D contextBallSprite)
    {
        ball = contextBall;
        playerDetectionArea = contextPlayerDetectionArea;
        carrier = contextCarrier;
        animationPlayer = contextAnimationPlayer;
        ballSprite = contextBallSprite;
    }
}
