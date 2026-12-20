using System;
using Game.Characters;

namespace Game.Utils;

public static class ScoreHelper
{
    public static string GetScoreText(int homeScore, int awayScore) => $"{homeScore} - {awayScore}";
    
    public static string GetCurrentScoreInfo(int homeScore, int awayScore, Player.Country homeTeam, Player.Country awayTeam)
    {
        if (homeScore == awayScore)
        {
            return $"TEAMS ARE TIED {homeScore} - {awayScore}";
        }
        if (homeScore > awayScore)
        {
            return $"{homeTeam} IS LEADING {homeScore} - {awayScore}";
        }
        return $"{awayTeam} IS LEADING {awayScore} - {homeScore}";
    }
    
    public static string GetFinalScoreInfo(int homeScore, int awayScore, Player.Country homeTeam, Player.Country awayTeam)
    {
        if (homeScore > awayScore)
        {
            return $"{homeTeam} WINS {homeScore} - {awayScore}";
        }
        return $"{awayTeam} WINS {awayScore} - {homeScore}";
    }
}
