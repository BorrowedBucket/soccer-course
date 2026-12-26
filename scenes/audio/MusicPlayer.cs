using Godot;
using System;
using System.Collections.Generic;

namespace Game.Sounds;

public partial class MusicPlayer : AudioStreamPlayer
{
    public static MusicPlayer Instance { get; private set; }
    public Music CurrentMusic { get; private set; } = Music.None;

    public enum Music
    {
        None,
        Gameplay,
        MainMenu,
        Tournament,
        Win
    }
    
    private readonly Dictionary<Music, AudioStream> musicMap = new()
    {
        { Music.None, null },
        { Music.Gameplay, GD.Load<AudioStream>("res://assets/music/gameplay.mp3") },
        { Music.MainMenu, GD.Load<AudioStream>("res://assets/music/menu.mp3") },
        { Music.Tournament, GD.Load<AudioStream>("res://assets/music/tournament.mp3") },
        { Music.Win, GD.Load<AudioStream>("res://assets/music/win.mp3") }
    };

    public override void _EnterTree()
    {
        Instance = this;
    }
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
    }
    
    public void PlayMusic(Music music)
    {
        if ( music != CurrentMusic && musicMap.TryGetValue(music, out var audioStream) )
        {
            CurrentMusic = music;
            Stream = audioStream;
            Play();
        }
    }
    

}
