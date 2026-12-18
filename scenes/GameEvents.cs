using System;
using Game.Characters;

namespace Game;

public static class GameEvents
{
    public static event Action<Player.Country> GoalScored;
    
    public static void RaiseGoalScored(Player.Country concedingTeam) => GoalScored?.Invoke(concedingTeam);
}

