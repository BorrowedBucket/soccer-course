using Game.Characters.States;
using Game.Balls;
using Godot;
using System.Collections.Generic;
using Game.Goals;

namespace Game.Characters;


public partial class Player : CharacterBody2D
{
    // Export variables
    [Export] public float Speed { get; private set; }
    [Export] public float Power { get; private set; }
    [Export] public Goal GoalHome { get; private set; }
    [Export] public Goal GoalAway { get; private set; }
    [Export] private Ball ball; 
    [Export] private ControlScheme controlScheme;

    // Node variables
    private AnimationPlayer animationPlayer;
    private Sprite2D playerSprite;
    private Area2D teammateDetectionArea;
    private Area2D ballDetectionArea;
    private Sprite2D controlSprite;
    
    // Variables
    public Vector2 Heading { get; private set; } = Vector2.Right;
    public float Height = 0.0f;
    public float HeightVelocity = 0.0f;
    private const float Gravity = 8.0f;
    private const float BallControlHeight = 8.0f;
    private PlayerState currentState;
    private PlayerStateFactory stateFactory = new();
    
    // Dictionaries
    private static readonly Dictionary<ControlScheme, Texture2D> ControlSchemeMap = new()
    {
        { ControlScheme.P1, GD.Load<Texture2D>("res://assets/art/props/1p.png") },
        { ControlScheme.P2, GD.Load<Texture2D>("res://assets/art/props/2p.png") },
        { ControlScheme.CPU, GD.Load<Texture2D>("res://assets/art/props/cpu.png") }
    };
    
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
        Shooting,
        Header,
        VolleyKick,
        BicycleKick,
        ChestControl
    }

    // Getters
    public ControlScheme Scheme => controlScheme;
    public bool HasBall => ball.Carrier == this;
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        playerSprite = GetNode<Sprite2D>("%PlayerSprite");
        teammateDetectionArea = GetNode<Area2D>("%TeammateDetectionArea");
        ballDetectionArea = GetNode<Area2D>("BallDetectionArea");
        controlSprite = GetNode<Sprite2D>("PlayerSprite/ControlSprite");

        SetControlTexture();
        
        SwitchState(State.Moving);
    }

    public override void _Process(double delta)
    {
        SetSpriteVisibility();
        
        FlipSprite();
    }

    public override void _PhysicsProcess(double delta)
    {
        ProcessGravity((float)delta);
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
    
    public void BallControl()
    {
        if (ball.Height > BallControlHeight)
        {
            SwitchState(Player.State.ChestControl);
        }
    }
    
    public bool IsFacingTargetGoal()
    {
        var toGoal = GlobalPosition.DirectionTo(GoalAway.GlobalPosition);
        return Heading.Dot(toGoal) > 0;
    }
    

    private void SwitchState(State state, PlayerStateData stateData = null)
    {
        currentState?.QueueFree();

        currentState = stateFactory.Create(state);
        currentState.Setup(this, stateData, animationPlayer, ball, teammateDetectionArea, ballDetectionArea);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "PlayerStateMachine: " + state;
        CallDeferred("add_child", currentState);
    }
    
    private void ProcessGravity(float delta)
    {
        if (Height > 0)
        {
            HeightVelocity -= Gravity * delta;
            Height += HeightVelocity;
            if (Height < 0)
            {
                Height = 0;
            }
        }

        playerSprite.Position = Vector2.Up * Height;
    }

    private void SetControlTexture()
    {
        controlSprite.Texture = ControlSchemeMap[controlScheme];
    }
    
    private void SetSpriteVisibility()
    {
        controlSprite.Visible = HasBall || (controlScheme != ControlScheme.CPU);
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
