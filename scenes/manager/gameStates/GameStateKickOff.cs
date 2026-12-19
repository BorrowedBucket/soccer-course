using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateKickOff : GameState
{
    public override void _EnterTree()
    {
        GD.Print("GameStateKickOff: EnterTree");
    }
}
