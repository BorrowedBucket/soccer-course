using Godot;
using System;
using Game.Balls;

namespace Game.Characters;

public class AIBehaviour
{
    private const int AITickFrequency = 200;
    
    private readonly Player player;
    private readonly Ball ball;
    private ulong nextAITickTime = Time.GetTicksMsec() + (ulong)GD.RandRange(0, AITickFrequency);
    
    public Vector2 GetOnDutySteeringForce() =>
        player.WeightOnDutySteering * player.Position.DirectionTo(ball.Position);

    public AIBehaviour(Player player, Ball ball)
    {
        this.player = player;
        this.ball = ball;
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
        totalSteeringForce += GetOnDutySteeringForce();
        totalSteeringForce = totalSteeringForce.LimitLength(1.0f);
        player.Velocity = totalSteeringForce * player.Speed;
    }

    private void PerformDecision()
    {
        
    }
}
