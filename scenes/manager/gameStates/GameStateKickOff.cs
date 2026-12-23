using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Characters;
using Game.Sounds;
using Game.Utils;

namespace Game.Managers.States;

public partial class GameStateKickOff : GameState
{
    private readonly List<Player.ControlScheme> validControlSchemes = new();
    
    public override void _EnterTree()
    {
        var countryServingKickOff = stateData?.ConcedingTeam ?? gameManager.CurrentMatch.HomeTeam;
        
        if (countryServingKickOff == gameManager.P1Country)
            validControlSchemes.Add(Player.ControlScheme.P1);
        if (countryServingKickOff == gameManager.P2Country)
            validControlSchemes.Add(Player.ControlScheme.P2);
        if (validControlSchemes.Count == 0)
            validControlSchemes.Add(Player.ControlScheme.P1);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (validControlSchemes.Any(s => KeyUtils.IsActionJustPressed(s, KeyUtils.InputAction.Pass)))
        {
            GameEvents.RaiseKickOffStarted();
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.Whistle);
            TransitionState(GameManager.State.InPlay);
        }
    }
}
