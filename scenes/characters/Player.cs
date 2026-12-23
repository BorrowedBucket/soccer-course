using Game.Characters.States;
using Game.Balls;
using Godot;
using System.Collections.Generic;
using System.Diagnostics;
using Game.Characters.AIBehaviours;
using Game.Goals;
using Game.Managers;
using Game.Resources;
using Game.Utils;

namespace Game.Characters;


public partial class Player : CharacterBody2D
{
    [Signal] public delegate void SwapRequestedEventHandler(Player requestingPlayer);
    
    // Export variables
    [Export] public float Speed { get; private set; }
    [Export] public float Power { get; private set; }
    [Export] public Goal OwnGoal { get; private set; }
    [Export] public Goal TargetGoal { get; private set; }
    [Export] private Ball ball; 
    [Export] private ControlScheme controlScheme = ControlScheme.CPU;

    // Node variables
    private AnimationPlayer animationPlayer;
    private Sprite2D playerSprite;
    private Area2D teammateDetectionArea;
    private Area2D ballDetectionArea;
    private Sprite2D controlSprite;
    private Area2D tackleDamageEmitterArea;
    private Area2D opponentDetectionArea;
    private Area2D permanentDamageEmitterArea;
    private CollisionShape2D goalieHandsCollider;
    private Node2D nodeRunParticles;
    private GpuParticles2D runParticles;
    
    
    // Variables
    public string PlayerFullName { get; private set; } = "";
    public Role PlayerRole { get; private set; } = Role.Midfield;
    public SkinColor PlayerSkinColor { get; private set; } = SkinColor.Medium;
    public Country PlayerCountry { get; private set; } = DataLoader.GetAllCountries()[0];
    public Vector2 Heading { get; set; } = Vector2.Right;
    public Vector2 SpawnPosition { get; private set; } = Vector2.Zero;
    public Vector2 KickOffPosition { get; private set; } = Vector2.Zero;
    public float Height = 0.0f;
    public float HeightVelocity = 0.0f;
    public float WeightOnDutySteering = 0.0f;
    private const float Gravity = 8.0f;
    private const float BallControlHeight = 8.0f;
    private const float WalkAnimationThreshold = 0.6f;
    private AIBehaviour aiBehaviour;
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
        ChestControl,
        Hurt,
        Diving,
        Celebrating,
        Mourning,
        Resetting
    }

    public enum Country
    {
        Default,
        France,
        Argentina,
        Brazil,
        England,
        Germany,
        Italy,
        Spain,
        USA
    }

    public enum Role
    {
        Goalie,
        Defense,
        Midfield,
        Offense
    }

    public enum SkinColor
    {
        Light,
        Medium,
        Dark
    }

    // Getters
    public ControlScheme Scheme => controlScheme;
    public bool HasBall => ball.Carrier == this;
    public bool CanCarryBall => currentState is { CanCarryBall: true };
    public void ProcessAI() => aiBehaviour.ProcessAI();
    
    // Events
    public void RequestSwap() => EmitSignalSwapRequested(this);
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        playerSprite = GetNode<Sprite2D>("%PlayerSprite");
        teammateDetectionArea = GetNode<Area2D>("%TeammateDetectionArea");
        ballDetectionArea = GetNode<Area2D>("%BallDetectionArea");
        controlSprite = GetNode<Sprite2D>("%ControlSprite");
        tackleDamageEmitterArea = GetNode<Area2D>("%TackleDamageEmitterArea");
        opponentDetectionArea = GetNode<Area2D>("%OpponentDetectionArea");
        goalieHandsCollider = GetNode<CollisionShape2D>("%GoalieHandsCollider");
        permanentDamageEmitterArea = GetNode<Area2D>("%PermanentDamageEmitterArea");
        nodeRunParticles = GetNode<Node2D>("%RootParticles");
        runParticles = GetNode<GpuParticles2D>("%RunParticles");
        
        tackleDamageEmitterArea.BodyEntered += OnTackleDamageEmitterAreaBodyEntered;
        permanentDamageEmitterArea.BodyEntered += OnTackleDamageEmitterAreaBodyEntered;
        opponentDetectionArea.BodyEntered += OnOpponentDetectionAreaBodyEntered;
        GameEvents.GoalScored += OnGoalScored;
        GameEvents.GameOver += OnGameOver;

        goalieHandsCollider.Disabled = PlayerRole != Role.Goalie;
        permanentDamageEmitterArea.Monitoring = PlayerRole == Role.Goalie;
        SpawnPosition = Position;
        SetShaderProperties();
        SetControlTexture();
        ResetToKickOffPosition();
        aiBehaviour = AIBehaviourFactory.Create(this, ball, opponentDetectionArea, teammateDetectionArea);
    }

    public override void _ExitTree()
    {
        GameEvents.GoalScored -= OnGoalScored;
        GameEvents.GameOver -= OnGameOver;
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

    public void Initialize(
        Vector2 contextPosition,
        Vector2 contextKickOffPosition,
        Ball contextBall,
        Goal contextOwnGoal,
        Goal contextTargetGoal,
        PlayerResource contextPlayerData,
        Country contextCountry)
    {
        Position = contextPosition;
        KickOffPosition = contextKickOffPosition;
        ball = contextBall;
        OwnGoal = contextOwnGoal;
        TargetGoal = contextTargetGoal;
        Speed = contextPlayerData.Speed;
        Power = contextPlayerData.Power;
        PlayerFullName = contextPlayerData.FullName;
        PlayerRole = contextPlayerData.Role;
        PlayerSkinColor = contextPlayerData.SkinColor;
        Heading = TargetGoal.Position.X < Position.X ? Vector2.Left : Vector2.Right;
        PlayerCountry = contextCountry;
    }
    
    public void SwitchState(State state, PlayerStateData stateData = null)
    {
        currentState?.QueueFree();

        currentState = stateFactory.Create(state);
        currentState.Setup(this, stateData, animationPlayer, ball, teammateDetectionArea, ballDetectionArea, tackleDamageEmitterArea);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "PlayerStateMachine: " + state;
        CallDeferred("add_child", currentState);
    }
        

    public void SetMovementAnimation()
    {
        var animationName = Velocity.Length() switch
        {
            < 1 => "idle",
            var v when v < WalkAnimationThreshold * Speed => "walk",
            _ => "run"
        };
        animationPlayer.Play(animationName);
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
            SwitchState(State.ChestControl);
        }
    }
    
    public bool IsFacingTargetGoal()
    {
        var toGoal = GlobalPosition.DirectionTo(TargetGoal.GlobalPosition);
        return Heading.Dot(toGoal) > 0;
    }
    
    public void FaceTowardsTargetGoal()
    {
        if (IsFacingTargetGoal() == false)
        {
            Heading *= -1;
        }
    }

    public void SetControlScheme(ControlScheme scheme)
    {
        controlScheme = scheme;
        SetControlTexture();

    }
    
    public void RequestPass(Player requestingPlayer)
    {
        if (HasBall && currentState is { CanPass: true })
        {
            var stateData = new PlayerStateData.Builder()
                .WithPassTarget(requestingPlayer)
                .Build();
            SwitchState(State.Passing, stateData);
        }
    }
    
    private void ProcessGravity(float delta)
    {
        if (Height > 0 || HeightVelocity > 0)
        {
            HeightVelocity -= Gravity * delta;
            Height += HeightVelocity;
            if (Height < 0)
            {
                Height = 0;
                HeightVelocity = 0;
            }
        }

        playerSprite.Position = Vector2.Up * Height;
    }
    
    private void OnAnimationComplete()
    {
        currentState?.OnAnimationComplete();
    }
    
    private void SetShaderProperties()
    {
        var material = (ShaderMaterial)playerSprite.Material;
        material.SetShaderParameter("team_color", (int)PlayerCountry);
        material.SetShaderParameter("skin_color", (int)PlayerSkinColor);
    }

    private void SetControlTexture()
    {
        controlSprite.Texture = ControlSchemeMap[controlScheme];
    }
    
    private void SetSpriteVisibility()
    {
        controlSprite.Visible = HasBall || (controlScheme != ControlScheme.CPU);
        runParticles.Emitting = Mathf.IsEqualApprox(Velocity.Length(), Speed);
    }
    
    private void FlipSprite()
    {
        var tackleAreaScale = tackleDamageEmitterArea.Scale;
        var opponentAreaScale = opponentDetectionArea.Scale;
        var nodeRunParticlesScale = nodeRunParticles.Scale;
        if (Heading == Vector2.Right)
        {
            playerSprite.FlipH = false;
            tackleAreaScale.X = 1;
            opponentAreaScale.X = 1;
            nodeRunParticlesScale.X = 1;
        }
        else if (Heading == Vector2.Left)
        {
            playerSprite.FlipH = true;
            tackleAreaScale.X = -1;
            opponentAreaScale.X = -1;
            nodeRunParticlesScale.X = -1;
        }
        tackleDamageEmitterArea.Scale = tackleAreaScale;
        opponentDetectionArea.Scale = opponentAreaScale;
        nodeRunParticles.Scale = nodeRunParticlesScale;
    }
    
    private void OnTackleDamageEmitterAreaBodyEntered(Node2D body)
    {
        if (body is Player otherPlayer && otherPlayer.PlayerCountry != PlayerCountry && otherPlayer.HasBall)
        {
            otherPlayer.GetHurt(Position.DirectionTo(otherPlayer.Position));
        }
    }
    
    private void OnOpponentDetectionAreaBodyEntered(Node2D body)
    {
        if (body is Player otherPlayer && otherPlayer.PlayerCountry != PlayerCountry)
        {
            // Handle opponent detection
        }
    }

    private void GetHurt(Vector2 hurtOrigin)
    {
        var stateData = new PlayerStateData.Builder()
            .WithHurtDirection(hurtOrigin)
            .Build();

        SwitchState(State.Hurt, stateData);
    }
    
    private void OnGoalScored(Country obj)
    {
        SwitchState(PlayerCountry == obj ? State.Mourning : State.Celebrating);
    }
    
    private void ResetToKickOffPosition()
    {
        var startPosition = PlayerCountry == GameManager.Instance.CurrentMatch.HomeTeam ? KickOffPosition : SpawnPosition;
        var stateData = new PlayerStateData.Builder()
            .WithResetPosition(startPosition)
            .Build();
        SwitchState(State.Resetting, stateData);
    }
    
    private void OnGameOver(Country winningCountry)
    {
        SwitchState(PlayerCountry == winningCountry ? State.Celebrating : State.Mourning);
    }
}
