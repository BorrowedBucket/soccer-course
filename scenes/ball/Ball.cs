using System.Linq;
using Game.Balls.States;
using Game.Characters;
using Godot;

namespace Game.Balls;

public partial class Ball : AnimatableBody2D
{
    // Export variables
    [Export] public float AirFriction;
    [Export] public float GroundFriction;
    
    // Node variables
    public Sprite2D BallSprite { get; private set; }
    public RayCast2D ScoringRaycast { get; private set; }
    private Area2D playerDetectionArea;
    private AnimationPlayer animationPlayer;
    private Sprite2D shadowSprite;
    private GpuParticles2D shotParticles;
    private Area2D playerProximityArea;
    
    // Variables
    public Player Carrier;
    public float Height = 0.0f;
    public float HeightVelocity = 0.0f;
    public float Bounciness { get; private set; } = 0.8f;
    public Vector2 Velocity { get; set; } = Vector2.Zero; // only set through ball and ball states. for others, call methods.
    private Vector2 spawnPosition = Vector2.Zero;
    private const float DistanceHighPass = 130.0f;
    private const float TumbleHeightVelocity = 180.0f;
    private const float DurationTumbleLock = 0.2f;
    private const float DurationPassLock = 0.5f;
    private const float KickOffPassDistance = 30.0f;
    private BallState currentState;
    private BallStateFactory stateFactory = new();
    
    
    // Enums
    public enum State
    {
        Carried,
        Freeform,
        Shot
    }
    
    // Getters
    public bool IsFreeform => currentState is BallStateFreeform;
    public bool CanAirInteract => currentState is { CanAirInteract: true };
    public bool CanAirConnect(float airConnectMinHeight, float airConnectMaxHeight) => airConnectMinHeight <= Height && Height <= airConnectMaxHeight;

    public override void _Ready()
    {
        playerDetectionArea = GetNode<Area2D>("%PlayerDetectionArea");
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        BallSprite = GetNode<Sprite2D>("%BallSprite");
        shadowSprite = GetNode<Sprite2D>("%ShadowSprite");
        ScoringRaycast = GetNode<RayCast2D>("%ScoringRaycast");
        shotParticles = GetNode<GpuParticles2D>("%ShotParticles");
        playerProximityArea = GetNode<Area2D>("%PlayerProximityArea");

        spawnPosition = Position;
        SwitchState(State.Freeform);
        
        GameEvents.TeamReset += OnTeamReset;
        GameEvents.KickOffStarted += OnKickOffStarted;
    }
    
    public override void _ExitTree()
    {
        GameEvents.TeamReset -= OnTeamReset;
        GameEvents.KickOffStarted -= OnKickOffStarted;
    }

    public override void _PhysicsProcess(double delta)
    {
        var shadowPosition = shadowSprite.Position;
        var ballPosition = BallSprite.Position;
        shadowPosition.X = ballPosition.X;
        shadowSprite.Position = shadowPosition;
        ScoringRaycast.Rotation = Velocity.Angle();
    }
    
    public void Shoot(Vector2 shootVelocity)
    {
        Velocity = shootVelocity;
        Carrier = null;
        
        SwitchState(State.Shot);
    }

    public void Pass(Vector2 destination, float lockDuration = DurationPassLock)
    {
        var direction = Position.DirectionTo(destination);
        var distance = Position.DistanceTo(destination);
        var intensity = Mathf.Sqrt(2 * distance * GroundFriction);
        Velocity = direction * intensity;
        if (distance > DistanceHighPass)
        {
            HeightVelocity = BallState.Gravity * distance / ((float)1.8 * intensity);
        }
        Carrier = null;
        
        var data = new BallStateData.Builder()
            .WithLockDuration(lockDuration)
            .Build();
        
        SwitchState(State.Freeform, data);
    }

    public void Tumble(Vector2 tumbleVelocity)
    {
        Velocity = tumbleVelocity;
        Carrier = null;
        HeightVelocity = TumbleHeightVelocity;
        
        var data = new BallStateData.Builder()
            .WithLockDuration(DurationTumbleLock)
            .Build();
        
        SwitchState(State.Freeform, data);
    }

    public void StopInNet()
    {
        Velocity = Vector2.Zero;
    }
    
    public bool IsHeadedTowardsGoal(Area2D goalScoringArea)
    {
        if (!ScoringRaycast.IsColliding())
            return false;
        return ScoringRaycast.GetCollider() == goalScoringArea;
    }
    
    public int GetProximityTeammatesCount(Player.Country team)
    {
        var players = playerProximityArea.GetOverlappingBodies();
        return players
            .OfType<Player>()
            .Count(player => player.PlayerCountry == team);

    }
    

    private void SwitchState(State state, BallStateData stateData = null)
    {
        currentState?.QueueFree();

        currentState = stateFactory.Create(state);
        currentState.Setup(this, stateData, playerDetectionArea, Carrier, animationPlayer, BallSprite, shotParticles);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "BallStateMachine";
        CallDeferred("add_child", currentState);
    }
    
    private void OnTeamReset()
    {
        Position = spawnPosition;
        Velocity = Vector2.Zero;
        Height = 0.0f;
        HeightVelocity = 0.0f;
        Carrier = null;
        SwitchState(State.Freeform);
    }
    
    private void OnKickOffStarted()
    {
        Pass(spawnPosition + Vector2.Down * KickOffPassDistance, 0.0f);
    }
    
}
