using Game.Balls;
using Godot;

namespace Game.Characters.States;

public partial class PlayerState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Player.State nextState, PlayerStateData stateData);

    protected Player player { get; private set; }
    protected Ball ball { get; private set; }
    protected AnimationPlayer animationPlayer { get; private set; }
    protected PlayerStateData stateData { get; private set; }
    protected Area2D teammateDetectionArea;
    protected Area2D ballDetectionArea;
    protected Area2D tackleDamageEmitterArea;

    public virtual bool CanCarryBall => false;
    public virtual bool CanPass => false;

    public void Setup(Player contextPlayer,
        PlayerStateData contextData,
        AnimationPlayer contextAnimationPlayer,
        Ball contextBall,
        Area2D contextTeammateDetectionArea,
        Area2D contextBallDetectionArea,
        Area2D contextTackleDamageEmitterArea)
    {
        player = contextPlayer;
        animationPlayer = contextAnimationPlayer;
        stateData = contextData;
        ball = contextBall;
        teammateDetectionArea = contextTeammateDetectionArea;
        ballDetectionArea = contextBallDetectionArea;
        tackleDamageEmitterArea = contextTackleDamageEmitterArea;
    }

    public virtual void TransitionState(Player.State nextState, PlayerStateData stateData = null)
    {
        EmitSignalStateTransitionRequested(nextState, stateData);
    }

    public virtual void OnAnimationComplete()
    {
        // Override it
    }
    
}
