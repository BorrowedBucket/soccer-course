using Godot;
using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Managers;
using Game.Sounds;
using Game.Utils;

namespace Game.HUD;

public partial class TeamSelectionScreen : Control
{
    [Export(PropertyHint.File, ".tscn")] private PackedScene flagSelectorPrefab;
    
    private const int NumberOfColumns = 4;
    private const int NumberOfRows = 2;
    private Vector2 flagAnchorPoint = new Vector2(35, 80);

    private Control flagsContainer;
    
    private readonly List<Vector2I> currentlySelectedFlag = [Vector2I.Zero, Vector2I.Zero];
    private readonly List<FlagSelector> flagSelectors = [];
    private readonly Dictionary<KeyUtils.InputAction, Vector2I> navigationDirections = new()
    {
        { KeyUtils.InputAction.Up, Vector2I.Up },
        { KeyUtils.InputAction.Down, Vector2I.Down },
        { KeyUtils.InputAction.Left, Vector2I.Left },
        { KeyUtils.InputAction.Right, Vector2I.Right }
    };
    
    public override void _Ready()
    {
        flagsContainer = GetNode<Control>("%FlagsContainer");
        PopulateFlags();
        PlaceSelectors();
    }

    public override void _Process(double delta)
    {
        for (int i = 0; i < flagSelectors.Count; i++)
        {
            var selector = flagSelectors[i];
            if (!selector.isSelected)
            {
                foreach (var direction in navigationDirections)
                {
                    if (KeyUtils.IsActionJustPressed(selector.controlScheme, direction.Key))
                    {
                        TryNavigate(i, direction.Value);
                    }
                }
            }
        }
    }
    
    private void TryNavigate(int selectorIndex, Vector2I direction)
    {
        var rect = new Rect2I(0, 0, NumberOfColumns, NumberOfRows);
        if (rect.HasPoint(currentlySelectedFlag[selectorIndex] + direction))
        {
            currentlySelectedFlag[selectorIndex] += direction;
            var flagIndex = currentlySelectedFlag[selectorIndex].X + currentlySelectedFlag[selectorIndex].Y * NumberOfColumns;
            flagSelectors[selectorIndex].Position = flagsContainer.GetChild<Control>(flagIndex).Position;
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.UINavigate);
        }
    }

    private void PopulateFlags()
    {
        for (int row = 0; row < NumberOfRows; row++)
        {
            for (int column = 0; column < NumberOfColumns; column++)
            {
                var flagTexture = new TextureRect();
                flagTexture.Position = flagAnchorPoint + new Vector2(column * 55, row * 50);
                var countryIndex = 1 + column + row * NumberOfColumns;
                var countryName = DataLoader.GetAllCountries()[countryIndex];
                flagTexture.Texture = FlagHelper.GetFlagTexture(countryName);
                flagTexture.Scale = new Vector2(2, 2);
                flagTexture.ZIndex = 1;
                flagsContainer.AddChild(flagTexture);
            }
        }
    }

    private void PlaceSelectors()
    {
        AddSelector(Player.ControlScheme.P1);
        
        if (!GameManager.Instance.IsSinglePlayer)
        {
            AddSelector(Player.ControlScheme.P2);
        }
    }

    private void AddSelector(Player.ControlScheme controlScheme)
    {
        var selector = flagSelectorPrefab.Instantiate<FlagSelector>();
        selector.Position = flagsContainer.GetChild<Control>(0).Position;
        selector.controlScheme = controlScheme;
        flagsContainer.AddChild(selector);
        flagSelectors.Add(selector);
    }
    
    
}
