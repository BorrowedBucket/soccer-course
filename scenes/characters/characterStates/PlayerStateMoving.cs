using Godot;
using Game.Utils;

namespace Game.Characters.States;

public partial class PlayerStateMoving : PlayerState
{
    public override void _Process(double delta)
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

        if (player.HasBall() && KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
        {
            EmitSignalStateTransitionRequested(Player.State.PreppingShot);
        }

        // if (player.Velocity != Vector2.Zero &&
        //     KeyUtils.IsActionJustPressed(player.Scheme, KeyUtils.InputAction.Shoot))
        // {
        //     EmitSignalStateTransitionRequested(Player.State.Tackling);
        // }
        
    }
}
