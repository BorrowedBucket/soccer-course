using Godot;
using Game.Utils;

namespace Game.Characters.States;

public partial class PlayerStateMoving : PlayerState
{
    
    public override bool CanCarryBall => true;
    public override bool CanPass => true;

    private bool CanTeammatePassBall =>
        ball.Carrier != null &&
        ball.Carrier.PlayerCountry == player.PlayerCountry &&
        ball.Carrier.Scheme == Player.ControlScheme.CPU;

    public override void _PhysicsProcess(double delta)
    {
        switch (player.Scheme)
        {
            case Player.ControlScheme.P1:
            case Player.ControlScheme.P2:
                HandleHumanMovement();
                break;
            case Player.ControlScheme.CPU:
                player.ProcessAI();
                break;
        }
        
        player.SetMovementAnimation();
        player.SetHeading();
    }

    public void HandleHumanMovement()
    {
        var direction = KeyUtils.GetInputVector(player.Scheme);
        player.Velocity = direction * player.Speed;
        
        if (player.Velocity != Vector2.Zero)
        {
            teammateDetectionArea.Rotation = player.Velocity.Angle();
        }

        if (player.HasBall)
        {
            if (KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Pass))
            {
                TransitionState(Player.State.Passing);
            }
            else if (KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
            {
                TransitionState(Player.State.PreppingShot);
            }
        }
        else if (CanTeammatePassBall && KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Pass))
        {
            ball.Carrier.RequestPass(player);
        }
        else if (ball.CanAirInteract && (KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot)))
        {
            if (player.Velocity == Vector2.Zero)
            {
                if (player.IsFacingTargetGoal())
                {
                    TransitionState(Player.State.VolleyKick);
                }
                else
                {
                    TransitionState(Player.State.BicycleKick);
                }
            }
            else
            {
                TransitionState(Player.State.Header);
            }
        }
        else if (!player.HasBall && player.Velocity != Vector2.Zero &&
            KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
        {
            TransitionState(Player.State.Tackling);
        }
    }
}
