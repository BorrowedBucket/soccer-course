using Godot;
using System;
using System.Linq;
using Game.Balls;
using Game.Goals;
using Game.Resources;
using Game.Utils;

namespace Game.Characters;

public partial class ActorsContainer : Node2D
{
    [Export] private Ball ball;
    [Export] private Goal goalHome;
    [Export] private Goal goalAway;
    [Export] private Player.Country teamHome;
    [Export] private Player.Country teamAway;
    [Export] private PackedScene playerPrefab;

    private Node2D spawns;

    public override void _Ready()
    {
        spawns = GetNode<Node2D>("%Spawns");

        SpawnPlayers(teamHome, goalHome);
        
        var flippedSpawn = spawns.Scale;
        flippedSpawn.X = -1;
        spawns.Scale = flippedSpawn;
        
        SpawnPlayers(teamAway, goalAway);

        var player = GetChildren().OfType<Player>().ElementAt(4);
        player.SetControlScheme(Player.ControlScheme.P1);
    }

    private void SpawnPlayers(Player.Country country, Goal ownGoal)
    {
        var players = DataLoader.GetSquad(country);
        var targetGoal = ownGoal == goalAway ? goalHome : goalAway;

        for (int i = 0; i < players.Count; i++)
        {
            Vector2 playerPosition = spawns.GetChild<Node2D>(i).GlobalPosition;
            var playerData = players[i];
            var player = SpawnPlayer(playerPosition, ball, ownGoal, targetGoal, playerData, country);
            AddChild(player);
        }
    }

    private Player SpawnPlayer(Vector2 playerPosition, Ball playerBall, Goal ownGoal, Goal targetGoal,
        PlayerResource playerResource, Player.Country country)
    {
        var player = playerPrefab.Instantiate<Player>();
        player.Initialize(playerPosition, playerBall, ownGoal, targetGoal, playerResource, country);
        return player;
    }
}
