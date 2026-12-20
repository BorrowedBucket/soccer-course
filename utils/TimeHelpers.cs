using Godot;
using System;
using Game.Managers;

namespace Game.Utils;

public class TimeHelpers
{
    public static string GetTimeText(float seconds)
    {
        var game = GameManager.Instance;

        if (game.TimeLeft <= 0)
        {
            return "OVERTIME";
        }
        
        int totalSecondsRoundedUp = Mathf.CeilToInt(game.TimeLeft);
        
        var minutesLeft = (totalSecondsRoundedUp / 60);
        var secondsLeft = (totalSecondsRoundedUp % 60);
        return $"{minutesLeft:00}:{secondsLeft:00}";
    }
}
