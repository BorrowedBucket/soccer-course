using Godot;
using System;
using System.Collections.Generic;

namespace Game.Screens;

public class ScreenFactory
{
    private readonly Dictionary<SoccerGame.ScreenState, PackedScene> screenPrefabs = new()
    {
        { SoccerGame.ScreenState.MainMenu, GD.Load<PackedScene>("res://scenes/screens/mainMenu/MainMenuScreen.tscn") },
        { SoccerGame.ScreenState.TeamSelection, GD.Load<PackedScene>("res://scenes/screens/teamSelection/TeamSelectionScreen.tscn") },
        { SoccerGame.ScreenState.TournamentSelection, GD.Load<PackedScene>("res://scenes/screens/tournament/TournamentScreen.tscn") },
        { SoccerGame.ScreenState.Match, GD.Load<PackedScene>("res://scenes/screens/world/WorldScreen.tscn") },
    };
    
    public Screen Create(SoccerGame.ScreenState screenState)
    {
        if (!screenPrefabs.TryGetValue(screenState, out var screenPrefab))
        {
            throw new ArgumentException($"No prefab found for screen state: {screenState}");
        }

        return screenPrefab.Instantiate<Screen>();
    }
}
