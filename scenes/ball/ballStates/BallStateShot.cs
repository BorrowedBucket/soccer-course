using Godot;

namespace Game.Balls.States;

public partial class BallStateShot : BallState
{
    private const float ShotSpriteScale = 0.8f;
    private const float ShotHeight = 5.0f;
    
    private Timer shotTimer;
    
    public override void _EnterTree()
    {
        SetBallAnimationFromVelocity();
        
        StartTheCount(1.0f);
        shotTimer.Start();

        var spriteScale = ballSprite.Scale;
        spriteScale.Y = ShotSpriteScale;
        ballSprite.Scale = spriteScale;
        ball.Height = ShotHeight;
        
        SetSpriteHeight();

    }

    public override void _PhysicsProcess(double delta)
    {
        SetSpriteHeight();
        
        if (MoveAndBounce((float)delta))
            EmitSignalStateTransitionRequested(Ball.State.Freeform);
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
    }
    
}
