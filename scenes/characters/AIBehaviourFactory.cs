using Godot;
using System;
using System.Collections.Generic;
using Game.Balls;

namespace Game.Characters.AIBehaviours;

public static class AIBehaviourFactory
{
    public static AIBehaviour Create(Player player, Ball ball, Area2D opponentDetectionArea)
        => player.PlayerRole switch
        {
            Player.Role.Goalie => new AIBehaviourGoalie(player, ball, opponentDetectionArea),
            _ => new AIBehaviourField(player, ball, opponentDetectionArea)
        };
}
