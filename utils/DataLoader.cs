using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using Game.Characters;
using Game.Resources;

namespace Game.Utils;

public partial class DataLoader : Node
{
    public record PlayerJson(string Name, int Skin, int Role, float Speed, float Power);
    public record TeamJson(string Country, List<PlayerJson> Players);
    
    private const string SquadsPath = "res://assets/json/squads.json";
    
    private static readonly List<Player.Country> AllCountries = [Player.Country.Default];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true, // "name" matches Name in C#
        AllowTrailingCommas = true, // squads.json has trailing commas
    };

    private static readonly Dictionary<Player.Country, List<PlayerResource>> Squads = new();

    public DataLoader()
    {
        string text = FileAccess.GetFileAsString(SquadsPath);
        if (string.IsNullOrEmpty(text))
        {
            GD.PrintErr($"Could not load {SquadsPath}: {FileAccess.GetOpenError()}");
            return;
        }

        var teams = JsonSerializer.Deserialize<List<TeamJson>>(text, JsonOptions);

        foreach (var team in teams)
        {
            if (!Enum.TryParse<Player.Country>(team.Country, ignoreCase: true, out var country))
            {
                GD.PrintErr($"Unknown country in {SquadsPath}: {team.Country}");
                continue;
            }
            Squads[country] = team.Players
                .Select(p => new PlayerResource(
                    p.Name,
                    (Player.SkinColor)p.Skin,
                    (Player.Role)p.Role,
                    p.Speed,
                    p.Power))
                .ToList();
            AllCountries.Add(country);
        }
    }

    public static List<PlayerResource> GetSquad(Player.Country country) =>
        Squads.GetValueOrDefault(country, []);
    
    public static IReadOnlyList<Player.Country> GetAllCountries()
    {
        return AllCountries;
    }
    
}
