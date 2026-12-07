using Godot;
using Game.Balls;

namespace Game.Balls.States;

public partial class BallStateCarried : BallState
{
    private readonly Vector2 offsetFromPlayer = new Vector2(10, 2);
    private Tween bounceTween;
    
    public override void _EnterTree()
    {
        System.Diagnostics.Debug.Assert(
        carrier != null,
        "The ball entered Carried without a carrier.");
    }

    public override void _ExitTree()
    {
        bounceTween?.Kill();
        ballSprite.Position = Vector2.Zero;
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
    }

    private void BallBounce()
    {
        bounceTween = CreateTween();

        var peakOffset = new Vector2(7f, -2f);
        var sprite = ball.BallSprite;
        var startOffset = new Vector2(
            sprite.Position.X * carrier.Heading.X,
            sprite.Position.Y);

        var applyOffset = Callable.From<Vector2>(offset =>
        {
            float x = carrier.Velocity == Vector2.Zero
                ? sprite.Position.X
                : carrier.Heading.X * offset.X;

            sprite.Position = new Vector2(x, offset.Y);
        });

        bounceTween.TweenMethod(applyOffset, startOffset, peakOffset, .3f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        bounceTween.TweenMethod(applyOffset, peakOffset, Vector2.Zero, .5f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.In);
    }
}
