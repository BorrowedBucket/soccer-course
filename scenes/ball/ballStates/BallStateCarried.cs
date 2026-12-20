using Godot;
using Game.Balls;

namespace Game.Balls.States;

public partial class BallStateCarried : BallState
{
    private readonly Vector2 offsetFromPlayer = new Vector2(10, 2);
    private Tween bounceTween;
    private Vector2 bounceOffset = Vector2.Zero;
    
    public override void _EnterTree()
    {
        System.Diagnostics.Debug.Assert(
        carrier != null,
        "The ball entered Carried without a carrier.");
        GameEvents.RaiseBallPossessed(carrier);
    }

    public override void _ExitTree()
    {
        bounceTween?.Kill();
        ballSprite.Position = Vector2.Zero;
        GameEvents.RaiseBallReleased();
    }

    public override void _PhysicsProcess(double delta)
    {
        var ballXOffset = offsetFromPlayer.X;
        var ballYOffset = offsetFromPlayer.Y;
        var ballDirection = carrier.Heading.X;
        
        ball.Position = carrier.Position + new Vector2(ballDirection * ballXOffset, ballYOffset);

        var isMoving = (carrier.Velocity != Vector2.Zero);
        switch (isMoving, ballDirection > 0)
        {
            case (false, _):
                animationPlayer.Play("idle");
                break;
            case (true, true):
                animationPlayer.Play("roll");
                animationPlayer.Advance(0);
                break;
            case (true, false):
                animationPlayer.PlayBackwards("roll");
                animationPlayer.Advance(0);
                break;
        }
        
        if (isMoving && (carrier.Velocity.X != 0) && (bounceTween == null || !bounceTween.IsRunning()))
        {
            BallBounce();
        }
        
        ProcessGravity((float)delta);
        UpdateSpritePosition();
    }

    private void BallBounce()
    {
        bounceTween = CreateTween();

        var peakOffset = new Vector2(7f, -2f);

        var applyOffset = Callable.From<Vector2>(offset =>
        {
            var isMoving = carrier.Velocity != Vector2.Zero;
            bounceOffset = new Vector2(
                isMoving ? offset.X : bounceOffset.X,
                offset.Y);
        });

        bounceTween.TweenMethod(applyOffset, bounceOffset, peakOffset, .3f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        bounceTween.TweenMethod(applyOffset, peakOffset, Vector2.Zero, .5f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.In);
    }

    private void UpdateSpritePosition()
    {
        ballSprite.Position = new Vector2(
            bounceOffset.X * carrier.Heading.X, // bounce sideways, in the facing direction
            bounceOffset.Y - ball.Height); // bounce up and down, plus height
    }
}
