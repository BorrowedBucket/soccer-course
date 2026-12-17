using Godot;
using System;
using System.Linq;
using Game.Balls;
using Game.Characters.States;

namespace Game.Characters.AIBehaviours;

public class AIBehaviour
{
    private const int AITickFrequency = 200;

    protected readonly Player player;
    protected readonly Ball ball;
    protected readonly Area2D opponentDetectionArea;
    protected readonly Area2D teammateDetectionArea;
    private ulong nextAITickTime = Time.GetTicksMsec() + (ulong)GD.RandRange(0, AITickFrequency);
    
    public Vector2 GetOnDutySteeringForce() =>
        player.WeightOnDutySteering * player.Position.DirectionTo(ball.Position);

    public AIBehaviour(Player player, Ball ball, Area2D opponentDetectionArea, Area2D teammateDetectionArea)
    {
        this.player = player;
        this.ball = ball;
        this.opponentDetectionArea = opponentDetectionArea;
        this.teammateDetectionArea = teammateDetectionArea;
    }

    public void ProcessAI()
    {
        if (Time.GetTicksMsec() < nextAITickTime)
            return;
       
        PerformMovement();
        PerformDecision();
        nextAITickTime = Time.GetTicksMsec() + AITickFrequency;
    }
    
    protected virtual void PerformMovement()
    {
        // Override it
    }
    
    protected virtual void PerformDecision()
    {
        // Override it
    }
    
    protected float GetBicircularWeight(Vector2 position, Vector2 centerTarget, float innerRadius, float outerRadius, float innerWeight, float outerWeight)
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
    
    protected bool IsBallCarriedByTeammate()
    {
        return ball.Carrier != null && ball.Carrier != player && ball.Carrier.PlayerCountry == player.PlayerCountry;
    }
    
    protected void FaceTowardsTargetGoal()
    {
        if (player.IsFacingTargetGoal() == false)
        {
            player.Heading *= -1;
        }
    }
    
    protected bool IsBallPossessedByOpponent()
    {
        return ball.Carrier != null && ball.Carrier.PlayerCountry != player.PlayerCountry;
    }

    protected bool HasOpponentInRange() =>
        opponentDetectionArea.GetOverlappingBodies()
            .OfType<Player>()
            .Any(opponent => opponent.PlayerCountry != player.PlayerCountry);
}
