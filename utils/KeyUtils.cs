using Godot;
using System.Collections.Generic;
using ControlScheme = Game.Characters.Player.ControlScheme;

namespace Game.Utils;

public partial class KeyUtils : Node
{
    public enum InputAction
    {
        Left,
        Right,
        Up,
        Down,
        Shoot,
        Pass
    }

    private static readonly Dictionary<ControlScheme, Dictionary<InputAction, string>> ActionsMap = new()
    {
        [ControlScheme.P1] = new()
        {
            [InputAction.Left] = "p1_left",
            [InputAction.Right] = "p1_right",
            [InputAction.Up] = "p1_up",
            [InputAction.Down] = "p1_down",
            [InputAction.Pass] = "p1_pass",
            [InputAction.Shoot] = "p1_shoot"
        },
        [ControlScheme.P2] = new()
        {
            [InputAction.Left] = "p2_left",
            [InputAction.Right] = "p2_right",
            [InputAction.Up] = "p2_up",
            [InputAction.Down] = "p2_down",
            [InputAction.Pass] = "p2_pass",
            [InputAction.Shoot] = "p2_shoot"
        }
    };

    public static Vector2 GetInputVector(ControlScheme controlScheme)
    {
        var map = ActionsMap[controlScheme];
        return Input.GetVector(map[InputAction.Left], map[InputAction.Right], map[InputAction.Up],
            map[InputAction.Down]);
    }

    public static bool IsActionPressed(ControlScheme controlScheme, InputAction inputAction)
    {
        var actionName = ActionsMap[controlScheme][inputAction];
        return Input.IsActionPressed(actionName);
    }
    
    public static bool IsActionJustPressed(ControlScheme controlScheme, InputAction inputAction)
    {
        var actionName = ActionsMap[controlScheme][inputAction];
        return Input.IsActionJustPressed(actionName);
    }
    
    public static bool IsActionJustReleased(ControlScheme controlScheme, InputAction inputAction)
    {
        var actionName = ActionsMap[controlScheme][inputAction];
        return Input.IsActionJustReleased(actionName);
    }
    
}
