using Godot;
using System;
using Game.Screens;

namespace Game;

public partial class SoccerGame : Node
{
    private Screen currentScreen;
    private ScreenFactory screenFactory = new();
    
    public enum ScreenState
    {
        MainMenu,
        TeamSelection,
        TournamentSelection,
        Match,
    }
    
    public override void _Ready()
    {
        SwitchScreen(ScreenState.MainMenu);
    }
    
    public void SwitchScreen(ScreenState screen, ScreenData screenData = null)
    {
        currentScreen?.QueueFree();
        
        currentScreen = screenFactory.Create(screen);
        currentScreen.Setup(this, screenData);
        currentScreen.ScreenTransitionRequested += SwitchScreen;
        currentScreen.Name = "PlayerStateMachine: " + screen;
        CallDeferred("add_child", currentScreen);
    }
}
