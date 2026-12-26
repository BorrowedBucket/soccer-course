using Godot;
using System;
using Game.Sounds;

namespace Game.Screens;

public partial class Screen : Node
{
    [Signal] public delegate void ScreenTransitionRequestedEventHandler(SoccerGame.ScreenState nextScreen, ScreenData screenData);

    [Export] public MusicPlayer.Music Music;
    
    protected SoccerGame Game { get; private set; }
    protected ScreenData ScreenData { get; private set; }
    
    public virtual void Setup(SoccerGame contextGame, ScreenData contextScreenData)
    {
        Game = contextGame;
        ScreenData = contextScreenData;
    }

    public override void _EnterTree()
    {
        MusicPlayer.Instance.PlayMusic(Music);
    }

    public virtual void TransitionScreen(SoccerGame.ScreenState nextScreen, ScreenData screenData = null)
    {
        EmitSignalScreenTransitionRequested(nextScreen, screenData);
    }
}
