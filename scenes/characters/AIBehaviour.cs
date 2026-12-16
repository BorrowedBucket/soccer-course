using Godot;
using System;
using System.Linq;
using Game.Balls;
using Game.Characters.States;

namespace Game.Characters;

public class AIBehaviour
{
    private const int AITickFrequency = 200;
    private const float SpreadAssistFactor = 0.8f;
    private const float ShotDistance = 150.0f;
    private const float ShotProbability = 0.3f;
    private const float TackleDistance = 15.0f;
    private const float TackleProbability = 0.3f;
    private const float PassProbability = 0.05f;
    
    private readonly Player player;
    private readonly Ball ball;
    private readonly Area2D opponentDetectionArea;
    private ulong nextAITickTime = Time.GetTicksMsec() + (ulong)GD.RandRange(0, AITickFrequency);
    
    public Vector2 GetOnDutySteeringForce() =>
        player.WeightOnDutySteering * player.Position.DirectionTo(ball.Position);

    public AIBehaviour(Player player, Ball ball, Area2D opponentDetectionArea)
    {
        this.player = player;
        this.ball = ball;
        this.opponentDetectionArea = opponentDetectionArea;
    }

    public void ProcessAI()
    {
        if (Time.GetTicksMsec() < nextAITickTime)
            return;
       
        PerformMovement();
        PerformDecision();
        nextAITickTime = Time.GetTicksMsec() + AITickFrequency;
    }

    private void PerformMovement()
    {
        var totalSteeringForce = Vector2.Zero;
        if (player.HasBall)
        {
            totalSteeringForce += GetCarrierSteeringForce();
        }
        else if (player.PlayerRole != Player.Role.Goalie)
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

    private void PerformDecision()
    {
        if (IsBallPossessedByOpponent() && player.Position.DistanceTo(ball.Position) < TackleDistance && GD.Randf() < TackleProbability)
        {
            player.SwitchState(Player.State.Tackling);
        }
        if (player.HasBall)
        {
            var target = player.TargetGoal.TargetCenterPosition;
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
        var target = player.TargetGoal.TargetCenterPosition;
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
    
    private float GetBicircularWeight(Vector2 position, Vector2 centerTarget, float innerRadius, float outerRadius, float innerWeight, float outerWeight)
    {
        var distanceToCenter = position.DistanceTo(centerTarget);
        if (distanceToCenter < innerRadius)
            return innerWeight;
        if (distanceToCenter > outerRadius)
            return outerWeight;

        var distanceToInnerRadius = distanceToCenter - innerRadius;
        var distanceBetweenRadii = outerRadius - innerRadius;
        return Mathf.Lerp(innerWeight, outerWeight, distanceToInnerRadius / distanceBetweenRadii);
    }
    
    private bool IsBallCarriedByTeammate()
    {
        return ball.Carrier != null && ball.Carrier != player && ball.Carrier.PlayerCountry == player.PlayerCountry;
    }
    
    private void FaceTowardsTargetGoal()
    {
        if (player.IsFacingTargetGoal() == false)
        {
            player.Heading *= -1;
        }
    }
    
    private bool IsBallPossessedByOpponent()
    {
        return ball.Carrier != null && ball.Carrier.PlayerCountry != player.PlayerCountry;
    }

    private bool IsOpponentInRange() =>
        opponentDetectionArea.GetOverlappingBodies()
            .OfType<Player>()
            .Any(opponent => opponent.PlayerCountry != player.PlayerCountry);
}
