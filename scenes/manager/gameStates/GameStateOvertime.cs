using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateOvertime : GameState
{
    public override void _EnterTree()
    {
        GD.Print("Overtime");
    }
}
