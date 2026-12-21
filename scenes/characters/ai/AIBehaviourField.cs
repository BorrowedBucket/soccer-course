using Godot;
using System;
using System.Linq;
using Game.Balls;
using Game.Characters.States;

namespace Game.Characters.AIBehaviours;

public class AIBehaviourField(Player player, Ball ball, Area2D opponentDetectionArea, Area2D teammateDetectionArea)
    : AIBehaviour(player, ball, opponentDetectionArea, teammateDetectionArea)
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
        else if (IsBallCarriedByTeammate())
        {
            totalSteeringForce += GetAssistFormationSteeringForce();
        }
        else
        {
            totalSteeringForce += GetOnDutySteeringForce();
            if (totalSteeringForce.LengthSquared() < 1)
            {
                if (IsBallPossessedByOpponent())
                {
                    totalSteeringForce += GetSpawnSteeringForce();
                }
                else if (ball.Carrier == null)
                {
                    totalSteeringForce += GetBallProximitySteeringForce();
                    totalSteeringForce += GetDensityAroundBallSteeringForce();
                }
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
                player.FaceTowardsTargetGoal();
                var shotDirection = player.Position.DirectionTo(player.TargetGoal.GetRandomPosition());
                var data = new PlayerStateData.Builder()
                    .WithShotDirection(shotDirection)
                    .WithShotPower(player.Power)
                    .Build();
                player.SwitchState(Player.State.Shooting, data);
            }
            else if (GD.Randf() < PassProbability && HasOpponentInRange() && HasTeammateInRange())
            {
                player.SwitchState(Player.State.Passing);
            }
        }
    }
    
    private Vector2 GetCarrierSteeringForce()
    {
        var target = player.TargetGoal.GetCenterPosition;
        var weight = GetBicircularWeight(player.Position, target, 100.0f, 150, 0, 1.0f);
        var direction = player.Position.DirectionTo(target);
        return weight * direction;
    }
    
    private Vector2 GetAssistFormationSteeringForce()
    {
        var spawnDifference = ball.Carrier.SpawnPosition - player.SpawnPosition;
        var assistDestination = ball.Carrier.Position - spawnDifference * SpreadAssistFactor;
        var weight = GetBicircularWeight(player.Position, assistDestination, 30.0f, 60.0f, 0.2f, 1.0f);
        var direction = player.Position.DirectionTo(assistDestination);
        return weight * direction;
    }
    
    private Vector2 GetBallProximitySteeringForce()
    {
        var weight = GetBicircularWeight(player.Position, ball.Position, 50.0f, 120.0f, 1.0f, 0.0f);
        var direction = player.Position.DirectionTo(ball.Position);
        return weight * direction;
    }

    private Vector2 GetSpawnSteeringForce()
    {
        var weight = GetBicircularWeight(player.Position, player.SpawnPosition, 30.0f, 100.0f, 0.0f, 1.0f);
        var direction = player.Position.DirectionTo(player.SpawnPosition);
        return weight * direction;
    }
    
    private bool HasTeammateInRange() =>
        teammateDetectionArea.GetOverlappingBodies()
            .OfType<Player>()
            .Any(teammate => teammate.PlayerCountry == player.PlayerCountry && teammate != player);
    
    private Vector2 GetDensityAroundBallSteeringForce()
    {
        var teammatesNearBall = ball.GetProximityTeammatesCount(player.PlayerCountry);
        if (teammatesNearBall == 0) return Vector2.Zero;
        var weight = 1 - 1.0f / teammatesNearBall;
        var direction = ball.Position.DirectionTo(player.Position);
        return weight * direction;
    }
}
