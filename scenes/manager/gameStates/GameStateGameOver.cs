using Godot;
using System;

namespace Game.Managers.States;

public partial class GameStateGameOver : GameState
{
    public override void _EnterTree()
    {
        var winningTeam = gameManager.GetLeadingTeam();
        GameEvents.RaiseGameOver(winningTeam);
    }
}
