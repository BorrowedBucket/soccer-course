using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateReset : GameState
{
    public override void _EnterTree()
    {
        GD.Print("Resetting game state...");
    }
}
