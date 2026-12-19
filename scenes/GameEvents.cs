using System;
using Game.Characters;

namespace Game;

public static class GameEvents
{
    public static event Action<Player.Country> GoalScored;
    public static event Action TeamReset; 
    public static event Action<Player> PlayerArrivedAtResetPosition; 
    public static event Action TeamIsReadyForKickOff;
    public static event Action KickOffStarted;
    
    public static void RaiseGoalScored(Player.Country concedingTeam) => GoalScored?.Invoke(concedingTeam);
    public static void RaiseTeamReset() => TeamReset?.Invoke();
    public static void RaisePlayerArrivedAtResetPosition(Player player) => PlayerArrivedAtResetPosition?.Invoke(player);
    public static void RaiseTeamIsReadyForKickOff() => TeamIsReadyForKickOff?.Invoke();
    public static void RaiseKickOffStarted() => KickOffStarted?.Invoke();
}

