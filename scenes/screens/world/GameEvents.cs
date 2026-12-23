using System;
using Godot;
using Game.Characters;

namespace Game;

public static class GameEvents
{
    public static event Action<Player.Country> GoalScored;
    public static event Action TeamReset; 
    public static event Action<Player> PlayerArrivedAtResetPosition; 
    public static event Action TeamIsReadyForKickOff;
    public static event Action KickOffStarted;
    public static event Action<Player> BallPossessed;
    public static event Action BallReleased;
    public static event Action ScoreUpdated;
    public static event Action<Player.Country> GameOver;
    public static event Action<Vector2, bool> ImpactReceived;
    
    public static void RaiseGoalScored(Player.Country concedingTeam) => GoalScored?.Invoke(concedingTeam);
    public static void RaiseTeamReset() => TeamReset?.Invoke();
    public static void RaisePlayerArrivedAtResetPosition(Player player) => PlayerArrivedAtResetPosition?.Invoke(player);
    public static void RaiseTeamIsReadyForKickOff() => TeamIsReadyForKickOff?.Invoke();
    public static void RaiseKickOffStarted() => KickOffStarted?.Invoke();
    public static void RaiseBallPossessed(Player player) => BallPossessed?.Invoke(player);
    public static void RaiseBallReleased() => BallReleased?.Invoke();
    public static void RaiseScoreUpdated() => ScoreUpdated?.Invoke();
    public static void RaiseGameOver(Player.Country winningTeam) => GameOver?.Invoke(winningTeam);
    public static void RaiseImpactReceived(Vector2 impactPosition, bool isHighImpact) => ImpactReceived?.Invoke(impactPosition, isHighImpact);
}

