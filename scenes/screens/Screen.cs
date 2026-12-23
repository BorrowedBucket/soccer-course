using Godot;
using System;

namespace Game.Screens;

public partial class Screen : Node
{
    [Signal] public delegate void ScreenTransitionRequestedEventHandler(SoccerGame.ScreenState nextScreen, ScreenData screenData);
    
    protected SoccerGame game { get; private set; }
    protected ScreenData screenData { get; private set; }
    
    public virtual void Setup(SoccerGame contextGame, ScreenData contextScreenData)
    {
        game = contextGame;
        screenData = contextScreenData;
    }
    
    public virtual void TransitionScreen(SoccerGame.ScreenState nextScreen, ScreenData screenData = null)
    {
        EmitSignalScreenTransitionRequested(nextScreen, screenData);
    }
}
