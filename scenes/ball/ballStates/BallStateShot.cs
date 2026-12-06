using Godot;

namespace Game.Balls.States;

public partial class BallStateShot : BallState
{
    private const float ShotSpriteScale = 0.8f;
    private const float ShotHeight = 5.0f;
    
    private Timer shotTimer;
    
    public override void _EnterTree()
    {
        StartTheCount(1.0f);
        shotTimer.Start();
        
        if (ball.Velocity.X > 0)
        {
            animationPlayer.Play("roll");
            animationPlayer.Advance(0);
        }
        else
        {
            animationPlayer.PlayBackwards("roll");
            animationPlayer.Advance(0);
        }

        var spriteScale = ballSprite.Scale;
        spriteScale.Y = ShotSpriteScale;
        ballSprite.Scale = spriteScale;
        ball.Height = -ShotHeight;

        var ballHeight = ballSprite.Position;
        ballHeight.Y = ball.Height;
        ballSprite.Position = ballHeight;

    }

    public override void _PhysicsProcess(double delta)
    {
        ball.MoveAndCollide(ball.Velocity * (float)delta);
    }

    public override void _ExitTree()
    {
        var neutralSpriteScale = ballSprite.Scale;
        neutralSpriteScale.Y = 1.0f;
        ballSprite.Scale = neutralSpriteScale;
    }

    private void StartTheCount(float duration)
    {
        shotTimer = new Timer();
        shotTimer.WaitTime = duration;
        shotTimer.OneShot = true;
        shotTimer.Timeout += OnShotTimerTimeout;
        
        AddChild(shotTimer);
    }
    
    private void OnShotTimerTimeout()
    {
        EmitSignalStateTransitionRequested(Ball.State.Freeform);
        animationPlayer.Play("idle");
        ball.Height = 0;
        ballSprite.Position = Vector2.Zero;
    }
    
}
