using Godot;
using Game.Ball;

namespace Game.Ball.States;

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

    public override void _Process(double delta)
    {
        var ballXOffset = offsetFromPlayer.X;
        var ballYOffset = offsetFromPlayer.Y;
        var ballDirection = carrier.heading.X;
        
        ball.Position = carrier.Position + new Vector2(ballDirection * ballXOffset, ballYOffset);

        var isMoving = (carrier.Velocity != Vector2.Zero);
        switch (isMoving)
        {
            case true when (ballDirection > 0):
                animationPlayer.Play("roll");
                animationPlayer.Advance(0);
                break;
            case true when (ballDirection < 0):
                animationPlayer.PlayBackwards("roll");
                animationPlayer.Advance(0);
                break;
            case false:
                animationPlayer.Play("idle");
                break;
        }
        
        if (isMoving && (bounceTween == null || !bounceTween.IsRunning()))
        {
            BallBounce();
        }

    }

    private void BallBounce()
    {
        bounceTween = CreateTween();

        var peakOffset = new Vector2(4f, -2f);
        var sprite = ball.ballSprite;
        var startOffset = new Vector2(
            sprite.Position.X * carrier.heading.X,
            sprite.Position.Y);

        var applyOffset = Callable.From<Vector2>(offset =>
        {
            float x = carrier.Velocity == Vector2.Zero
                ? sprite.Position.X
                : carrier.heading.X * offset.X;

            sprite.Position = new Vector2(x, offset.Y);
        });

        bounceTween.TweenMethod(applyOffset, startOffset, peakOffset, .2f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        bounceTween.TweenMethod(applyOffset, peakOffset, Vector2.Zero, .1f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.In);
    }
}
