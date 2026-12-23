using Godot;
using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Managers;
using Game.Sounds;
using Game.Utils;

namespace Game.Screens;

public partial class MainMenuScreen : Screen
{
    private TextureRect singlePlayerTexture;
    private TextureRect twoPlayersTexture;
    private TextureRect selectionIcon;
    
    private int currentSelectedIndex = 0;
    private bool isMenuActive;
    
    private readonly (Texture2D Normal, Texture2D Selected)[] menuTextures =
    [
        (GD.Load<Texture2D>("res://assets/art/ui/mainmenu/1-player.png"),
            GD.Load<Texture2D>("res://assets/art/ui/mainmenu/1-player-selected.png")),
        (GD.Load<Texture2D>("res://assets/art/ui/mainmenu/2-players.png"),
            GD.Load<Texture2D>("res://assets/art/ui/mainmenu/2-players-selected.png")),
    ];

    private TextureRect[] selectableMenuNodes;

    public override void _Ready()
    {
        singlePlayerTexture = GetNode<TextureRect>("%SinglePlayerTexture");
        twoPlayersTexture = GetNode<TextureRect>("%TwoPlayersTexture");
        selectionIcon = GetNode<TextureRect>("%SelectionIcon");
        
        selectableMenuNodes = new[] { singlePlayerTexture, twoPlayersTexture };

        RefreshUI();

    }
    
    public override void _Process(double delta)
    {
        if (!isMenuActive)
        {
            return;
        }
        
        if (KeyUtils.IsActionJustPressed(Player.ControlScheme.P1, KeyUtils.InputAction.Up))
        {
            ChangeSelectedIndex(currentSelectedIndex - 1);
        }
        else if (KeyUtils.IsActionJustPressed(Player.ControlScheme.P1, KeyUtils.InputAction.Down))
        {
            ChangeSelectedIndex(currentSelectedIndex + 1);
        }
        else if (KeyUtils.IsActionJustPressed(Player.ControlScheme.P1, KeyUtils.InputAction.Shoot))
        {
            SubmitSelection();
        }
    }

    private void RefreshUI()
    {
        for (int i = 0; i < selectableMenuNodes.Length; i++)
        {
            if (i == currentSelectedIndex)
            {
                selectableMenuNodes[i].Texture = menuTextures[i].Selected;
                selectionIcon.Position = selectableMenuNodes[i].Position + Vector2.Left * 25;
            }
            else
            {
                selectableMenuNodes[i].Texture = menuTextures[i].Normal;
            }
        }
    }
    
    private void ChangeSelectedIndex(int newIndex)
    {
        currentSelectedIndex = Mathf.Clamp(newIndex, 0, selectableMenuNodes.Length - 1);
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.UINavigate);
        RefreshUI();
    }

    private void SubmitSelection()
    {
        SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.UISelect);
        
        var defaultCountry = DataLoader.GetAllCountries()[1];
        Player.Country? player2Country = currentSelectedIndex == 0 ? null : defaultCountry;
        GameManager.Instance.SetPlayerCountries(defaultCountry, player2Country);
        TransitionScreen(SoccerGame.ScreenState.TeamSelection);
    }
    
    private void OnSetActive()
    {
        RefreshUI();
        isMenuActive = true;
    }
}
