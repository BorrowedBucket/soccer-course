using Godot;
using System;
using Game.Balls;
using Game.Characters.States;

namespace Game.Characters.AIBehaviours;

public class AIBehaviourField(Player player, Ball ball, Area2D opponentDetectionArea)
    : AIBehaviour(player, ball, opponentDetectionArea)
{
    private const float SpreadAssistFactor = 0.8f;
    private const float ShotDistance = 150.0f;
    private const float ShotProbability = 0.3f;
    private const float TackleDistance = 15.0f;
    private const float TackleProbability = 0.3f;
    private const float PassProbability = 0.05f;
    
    protected override void PerformMovement()
    {
        var totalSteeringForce = Vector2.Zero;
        if (player.HasBall)
        {
            totalSteeringForce += GetCarrierSteeringForce();
        }
        else
        {
            totalSteeringForce += GetOnDutySteeringForce();
            if (IsBallCarriedByTeammate())
            {
                totalSteeringForce += GetAssistFormationSteeringForce();
            }
        }
        totalSteeringForce = totalSteeringForce.LimitLength(1.0f);
        player.Velocity = totalSteeringForce * player.Speed;
    }

    protected override void PerformDecision()
    {
        if (IsBallPossessedByOpponent() && player.Position.DistanceTo(ball.Position) < TackleDistance && GD.Randf() < TackleProbability)
        {
            player.SwitchState(Player.State.Tackling);
        }
        if (player.HasBall)
        {
            var target = player.TargetGoal.GetCenterPosition;
            if (player.Position.DistanceTo(target) < ShotDistance && GD.Randf() < ShotProbability)
            {
                FaceTowardsTargetGoal();
                var shotDirection = player.Position.DirectionTo(player.TargetGoal.GetRandomPosition());
                var data = new PlayerStateData.Builder()
                    .WithShotDirection(shotDirection)
                    .WithShotPower(player.Power)
                    .Build();
                player.SwitchState(Player.State.Shooting, data);
            }
            else if (IsOpponentInRange() && GD.Randf() < PassProbability)
            {
                player.SwitchState(Player.State.Passing);
            }
        }
    }
    
    private Vector2 GetCarrierSteeringForce()
    {
        var target = player.TargetGoal.GetCenterPosition;
        var direction = player.Position.DirectionTo(target);
        var weight = GetBicircularWeight(player.Position, target, 100.0f, 150, 0, 1.0f);
        return weight * direction;
    }
    
    private Vector2 GetAssistFormationSteeringForce()
    {
        var spawnDifference = ball.Carrier.SpawnPosition - player.SpawnPosition;
        var assistDestination = ball.Carrier.Position - spawnDifference * SpreadAssistFactor;
        var direction = player.Position.DirectionTo(assistDestination);
        var weight = GetBicircularWeight(player.Position, assistDestination, 30.0f, 60.0f, 0.2f, 1.0f);
        return weight * direction;
    }
}
