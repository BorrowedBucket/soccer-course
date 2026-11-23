using Game.Ball.States;
using Game.Characters;
using Godot;

namespace Game.Ball;

public partial class Ball : AnimatableBody2D
{
    // Node variables
    private Area2D playerDetectionArea;
    
    // Variables
    private Vector2 velocity = Vector2.Zero;
    private BallState currentState;
    private BallStateFactory stateFactory = new();
    public Player carrier;
    
    // Enums
    public enum State
    {
        Carried,
        Freeform,
        Shot
    }

    public override void _Ready()
    {
        playerDetectionArea = GetNode<Area2D>("%PlayerDetectionArea");
        
        SwitchState(State.Freeform);
    }

    private void SwitchState(State state)
    {
        if (currentState != null)
        {
            currentState.QueueFree();
        }

        currentState = stateFactory.Create(state);
        currentState.Setup(this, playerDetectionArea);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "BallStateMachine";
        CallDeferred("add_child", currentState);
    }
    
}
