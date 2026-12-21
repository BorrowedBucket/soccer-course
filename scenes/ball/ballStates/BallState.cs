using Game.Characters;
using Game.Sounds;
using Godot;

namespace Game.Balls.States;

public partial class BallState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Ball.State nextState, BallStateData stateData);

    // Variables
    public const float Gravity = 600.0f;
    
    // Getters
    public virtual bool CanAirInteract => false;
    
    // References
    protected Ball ball { get; private set; }
    protected Area2D playerDetectionArea { get; private set; }
    protected Player carrier { get; private set; }
    protected AnimationPlayer animationPlayer { get; private set; }
    protected Sprite2D ballSprite { get; private set; }
    protected GpuParticles2D shotParticles { get; private set; }
    protected BallStateData stateData { get; private set; }
    
    public void Setup(
        Ball contextBall,
        BallStateData contextStateData,
        Area2D contextPlayerDetectionArea,
        Player contextCarrier,
        AnimationPlayer contextAnimationPlayer,
        Sprite2D contextBallSprite,
        GpuParticles2D contextShotParticles)
    {
        ball = contextBall;
        stateData = contextStateData ?? new BallStateData();
        playerDetectionArea = contextPlayerDetectionArea;
        carrier = contextCarrier;
        animationPlayer = contextAnimationPlayer;
        ballSprite = contextBallSprite;
        shotParticles = contextShotParticles;
    }
    
    protected void SetBallAnimationFromVelocity()
    {
        if (ball.Velocity == Vector2.Zero)
        {
            animationPlayer.Play("idle");
        }
        else if (ball.Velocity.X > 0)
        {
            animationPlayer.Play("roll");
            animationPlayer.Advance(0);
        }
        else
        {
            animationPlayer.PlayBackwards("roll");
            animationPlayer.Advance(0);
        }
    }
    
    public virtual void TransitionState(Ball.State nextState, BallStateData stateData = null)
    {
        EmitSignalStateTransitionRequested(nextState, stateData);
    }

    protected void ProcessGravity(float delta, float bounciness = 0.0f)
    {
        // if (ball.Height > 0 || ball.HeightVelocity > 0)
        // {
        //     ball.HeightVelocity -= Gravity * delta;
        //     ball.Height += ball.HeightVelocity * delta;
        //
        //     if (ball.Height < 0)
        //     {
        //         ball.Height = 0;
        //         if (bounciness > 0 && ball.HeightVelocity < 0)
        //         {
        //             ball.HeightVelocity = -ball.HeightVelocity * bounciness;
        //             ball.Velocity *= bounciness;
        //         }
        //     }
        // }

        if (ball.Height <= 0 && ball.HeightVelocity <= 0)
            return;
        
        ball.HeightVelocity -= Gravity * delta;
        ball.Height += ball.HeightVelocity * delta;

        if (ball.Height >= 0)
            return;

        ball.Height = 0;

        if (bounciness > 0 && ball.HeightVelocity < 0)
        {
            ball.HeightVelocity = -ball.HeightVelocity * bounciness;
            ball.Velocity *= bounciness;
        }
        else
        {
            ball.HeightVelocity = 0;
        }
    }

    protected void SetSpriteHeight()
    {
        var spritePosition = ballSprite.Position;
        spritePosition.Y = -ball.Height;
        ballSprite.Position = spritePosition;
    }

    protected bool MoveAndBounce(float delta)
    {
        var collision = ball.MoveAndCollide(ball.Velocity * delta);
        if (collision == null)
            return false;

        ball.Velocity = ball.Velocity.Bounce(collision.GetNormal()) * ball.Bounciness;
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Bounce);
        return true;
    }
}
