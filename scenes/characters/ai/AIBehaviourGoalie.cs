using Godot;
using System;
using Game.Balls;

namespace Game.Characters.AIBehaviours;

public class AIBehaviourGoalie(Player player, Ball ball, Area2D opponentDetectionArea, Area2D teammateDetectionArea)
    : AIBehaviour(player, ball, opponentDetectionArea, teammateDetectionArea)
{
    private const float ProximityConcern = 10.0f;
    
    protected override void PerformMovement()
    {
        var totalSteeringForce = GetGoalieSteeringForce();
        
        
        
        totalSteeringForce = totalSteeringForce.LimitLength(1.0f);
        player.Velocity = totalSteeringForce * player.Speed;
    }
    
    protected override void PerformDecision()
    {
        if (ball.IsHeadedTowardsGoal(player.OwnGoal.ScoringArea))
        {
            player.SwitchState(Player.State.Diving);
        }
    }
    
    private Vector2 GetGoalieSteeringForce()
    {
        var topPosition = player.OwnGoal.GetTopPosition;
        var centerPosition = player.SpawnPosition;
        var bottomPosition = player.OwnGoal.GetBottomPosition;
        
        var targetVertical = Mathf.Clamp(ball.Position.Y, topPosition.Y, bottomPosition.Y);
        var destination = new Vector2(centerPosition.X, targetVertical);
        var direction = player.Position.DirectionTo(destination);
        var distanceToDestination = player.Position.DistanceTo(destination);
        
        var weight = Mathf.Clamp(distanceToDestination / ProximityConcern, 0.0f, 1.0f);
        
        return weight * direction;
    }
}
