using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Characters;
using Game.Screens;
using Game.Utils;

namespace Game.Screens;

public class Tournament
{
    public Stage CurrentStage { get; private set; } = Stage.QuarterFinals;
    public Player.Country Winner { get; private set; }
    
    public enum Stage
    {
        QuarterFinals,
        SemiFinals,
        Finals,
        Completed
    }

    public readonly Dictionary<Stage, List<Match>> Matches = new()
    {
        { Stage.QuarterFinals, new List<Match>() },
        { Stage.SemiFinals, new List<Match>() },
        { Stage.Finals, new List<Match>() },
    };

    public Tournament()
    {
        var countries = DataLoader.GetAllCountries().Skip(1).Take(8).ToArray();
        Random.Shared.Shuffle(countries);
        CreateBracket(Stage.QuarterFinals, countries);
    }
    
    public void AdvanceToNextStage()
    {
        if (CurrentStage < Stage.Completed)
        {
            var stageMatches = Matches[CurrentStage];
            var winners = new List<Player.Country>();
            foreach (var match in stageMatches)
            {
                match.ResolveWinner();
                winners.Add(match.Winner.Value);
            }
            CurrentStage++;
            
            if (CurrentStage < Stage.Completed)
            {
                CreateBracket(CurrentStage, winners.ToArray());
            }
            else
            {
                Winner = winners[0];
            }
        }
    }

    private void CreateBracket(Stage stage, Player.Country[] countries)
    {
        for (int i = 0; i < countries.Length / 2f; i++)
        {
            var match = new Match(countries[i * 2], countries[i * 2 + 1]);
            Matches[stage].Add(match);
        }
    }
    

}
