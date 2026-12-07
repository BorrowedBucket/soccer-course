using Game.Characters.States;
using Game.Balls;
using Godot;

namespace Game.Characters;


public partial class Player : CharacterBody2D
{
    // Export variables
    [Export] public float Speed { get; private set; }
    [Export] public float Power { get; private set; }
    [Export] private Ball ball; 
    [Export] private ControlScheme controlScheme;

    // Node variables
    private AnimationPlayer animationPlayer;
    private Sprite2D playerSprite;
    private Area2D teammateDetectionArea;
    
    // Variables
    public Vector2 Heading { get; private set; } = Vector2.Right;
    private PlayerState currentState;
    private PlayerStateFactory stateFactory = new();
    
    // Enums
    public enum ControlScheme
    {
        P1,
        P2,
        CPU
    }

    public enum State
    {
        Moving,
        Passing,
        Tackling,
        Recovering,
        PreppingShot,
        Shooting
    }

    public ControlScheme Scheme => controlScheme;
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        playerSprite = GetNode<Sprite2D>("%PlayerSprite");
        teammateDetectionArea = GetNode<Area2D>("%TeammateDetectionArea");
        
        SwitchState(State.Moving);
    }

    public override void _Process(double delta)
    {
        
        FlipSprite();
        
    }

    public override void _PhysicsProcess(double delta)
    {
        MoveAndSlide();
    }

    public void SetMovementAnimation()
    {
        var animation = Velocity != Vector2.Zero ? "run" : "idle";
        animationPlayer.Play(animation);
    }

    public void SetHeading()
    {
        Heading = Velocity.X switch
        {
            > 0 => Vector2.Right,
            < 0 => Vector2.Left,
            _ => Heading
        };
    }
    
    public bool HasBall()
    {
        return ball.Carrier == this;
    }

    private void SwitchState(State state, PlayerStateData stateData = null)
    {
        if (currentState != null)
        {
            currentState.QueueFree();
        }

        currentState = stateFactory.Create(state);
        currentState.Setup(this, stateData, animationPlayer, ball, teammateDetectionArea);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "PlayerStateMachine: " + state;
        CallDeferred("add_child", currentState);
    }
    
    private void FlipSprite()
    {
        playerSprite.FlipH = Heading == Vector2.Left;
    }

    private void OnAnimationComplete()
    {
        currentState?.OnAnimationComplete();
    }


}
