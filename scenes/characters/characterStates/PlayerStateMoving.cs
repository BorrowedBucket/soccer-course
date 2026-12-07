using Godot;
using Game.Utils;

namespace Game.Characters.States;

public partial class PlayerStateMoving : PlayerState
{

    public override void _PhysicsProcess(double delta)
    {
        switch (player.Scheme)
        {
            case Player.ControlScheme.P1:
            case Player.ControlScheme.P2:
                HandleHumanMovement();
                break;
            case Player.ControlScheme.CPU:
                // temp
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

        if (player.HasBall() && KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
        {
            TransitionState(Player.State.PreppingShot);
        }
        if (player.HasBall() && KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Pass))
        {
            TransitionState(Player.State.Passing);
        }

        if (!player.HasBall() && player.Velocity != Vector2.Zero &&
            KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
        {
            TransitionState(Player.State.Tackling);
        }
        
    }
}
