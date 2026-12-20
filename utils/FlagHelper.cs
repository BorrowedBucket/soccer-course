using Godot;
using System;
using Game.Characters;

namespace Game.Utils;

public static class FlagHelper
{
    public static Texture2D GetFlagTexture(Player.Country country) =>
        GD.Load<Texture2D>($"res://assets/art/ui/flags/flag-{country.ToString().ToLowerInvariant()}.png");
}
