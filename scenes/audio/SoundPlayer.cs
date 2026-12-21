using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Sounds;

public partial class SoundPlayer : Node
{
    public static SoundPlayer Instance { get; private set; }

    private const int NumberOfChannels = 4;

    public enum Sound
    {
        Bounce,
        Hurt,
        Pass,
        PowerShot,
        Shoot,
        Tackle,
        UINavigate,
        UISelect,
        Whistle
    }

    private readonly Dictionary<Sound, AudioStream> soundMap = new() 
    {
        { Sound.Bounce, GD.Load<AudioStream>("res://assets/sfx/bounce.wav") },
        { Sound.Hurt, GD.Load<AudioStream>("res://assets/sfx/hurt.wav") },
        { Sound.Pass, GD.Load<AudioStream>("res://assets/sfx/pass.wav") },
        { Sound.PowerShot, GD.Load<AudioStream>("res://assets/sfx/power-shot.wav") },
        { Sound.Shoot, GD.Load<AudioStream>("res://assets/sfx/shoot.wav") },
        { Sound.Tackle, GD.Load<AudioStream>("res://assets/sfx/tackle.wav") },
        { Sound.UINavigate, GD.Load<AudioStream>("res://assets/sfx/ui-navigate.wav") },
        { Sound.UISelect, GD.Load<AudioStream>("res://assets/sfx/ui-select.wav") },
        { Sound.Whistle, GD.Load<AudioStream>("res://assets/sfx/whistle.wav") }
    };
    
    private readonly List<AudioStreamPlayer> audioChannels = new();

    public override void _EnterTree()
    {
        Instance = this;
    }
    
    public override void _Ready()
    {
        for (int i = 0; i < NumberOfChannels; i++)
        {
            var audioChannel = new AudioStreamPlayer();
            AddChild(audioChannel);
            audioChannels.Add(audioChannel);
        }
    }
    
    private AudioStreamPlayer GetFirstAvailableAudioChannel() =>
        audioChannels.FirstOrDefault(channel => !channel.Playing);
    
    public void PlaySound(Sound sound)
    {
        var audioChannel = GetFirstAvailableAudioChannel();
        if (audioChannel == null) return;
            audioChannel.Stream = soundMap[sound];
            audioChannel.Play();
    }
}
