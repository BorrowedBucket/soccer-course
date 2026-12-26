using Godot;
using System;
using Game.Characters;

namespace Game.Screens;

public class Match
{
    public Player.Country HomeTeam;
    public Player.Country AwayTeam;
    public int HomeScore;
    public int AwayScore;
    public string FinalScore;
    public Player.Country? Winner;
    
    public Match(Player.Country homeTeam, Player.Country awayTeam)
    {
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;
    }
    
    public bool IsGameTied => HomeScore == AwayScore;
    public bool HasAnyoneScored() => HomeScore > 0 || AwayScore > 0;

    public void IncreaseScore(Player.Country countryScoredOn)
    {
        if (countryScoredOn == HomeTeam)
        {
            AwayScore++;
        }
        else
        {
            HomeScore++;
        }
        
        UpdateMatchInfo();
    }
    
    public void ResolveWinner()
    {
        while (IsGameTied)
        {
            HomeScore = GD.RandRange(0, 5);
            AwayScore = GD.RandRange(0, 5);
        }
        UpdateMatchInfo();
    }

    private void UpdateMatchInfo()
    {
        Winner = HomeScore > AwayScore ? HomeTeam : AwayTeam;
        FinalScore = $"{Mathf.Max(HomeScore, AwayScore)} - {Mathf.Min(HomeScore, AwayScore)}";
    }
    
}
