using Game.Balls.States;
using Game.Characters;
using Godot;

namespace Game.Balls;

public partial class Ball : AnimatableBody2D
{
    // Export variables

    
    // Node variables
    private Area2D playerDetectionArea;
    public AnimationPlayer animationPlayer;
    public Sprite2D ballSprite;
    private Sprite2D shadowSprite;
    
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
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        ballSprite = GetNode<Sprite2D>("%BallSprite");
        shadowSprite = GetNode<Sprite2D>("%ShadowSprite");

        SwitchState(State.Freeform);
    }

    public override void _Process(double delta)
    {
        var shadowPosition = shadowSprite.Position;
        var ballPosition = ballSprite.Position;
        shadowPosition.X = ballPosition.X;
        shadowSprite.Position = shadowPosition;
    }

    private void SwitchState(State state)
    {
        if (currentState != null)
        {
            currentState.QueueFree();
        }

        currentState = stateFactory.Create(state);
        currentState.Setup(this, playerDetectionArea, carrier, animationPlayer);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "BallStateMachine";
        CallDeferred("add_child", currentState);
    }
    
}
