using Godot;
using System;
using Game.Characters;
using Game.Sounds;
using Game.Utils;

namespace Game.Screens;

public partial class FlagSelector : Control
{
    [Signal] public delegate void FlagSelectedEventHandler();
    
    private TextureRect indicator1P;
    private TextureRect indicator2P;
    private AnimationPlayer animationPlayer;
    
    public Player.ControlScheme controlScheme = Player.ControlScheme.P1;
    public bool isSelected { get; private set; } = false;
    
    public override void _Ready()
    {
        indicator1P = GetNode<TextureRect>("%Indicator1P");
        indicator2P = GetNode<TextureRect>("%Indicator2P");
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        
        indicator1P.Visible = controlScheme == Player.ControlScheme.P1;
        indicator2P.Visible = controlScheme == Player.ControlScheme.P2;
    }

    public override void _Process(double delta)
    {
        if (!isSelected && KeyUtils.IsActionJustPressed(controlScheme, KeyUtils.InputAction.Shoot))
        {
            isSelected = true;
            animationPlayer.Play("selected");
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.UISelect);
            EmitSignalFlagSelected();
        }
        else if (isSelected && KeyUtils.IsActionJustPressed(controlScheme, KeyUtils.InputAction.Pass))
        {
            isSelected = false;
            animationPlayer.PlayBackwards("selecting");
        }
    }
}
