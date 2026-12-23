using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Balls;
using Game.Goals;
using Game.Resources;
using Game.Managers;
using Game.Utils;

namespace Game.Characters;

public partial class ActorsContainer : Node2D
{
    [Export(PropertyHint.File, ".tscn")] private string sparkPrefabPath;
    
    [Export] private Ball ball;
    [Export] private Goal goalHome;
    [Export] private Goal goalAway;
    // [Export] private Player.Country teamHome;
    // [Export] private Player.Country teamAway;
    [Export] private Node2D kickOffs;
    [Export] private PackedScene playerPrefab;

    private const int DurationWeightOnDutySteering = 200;

    private readonly List <Player> playersThatArrivedAtResetPosition = new();
    private List<Player> squadHome = new();
    private List<Player> squadAway = new();
    private Node2D spawns;
    private ulong nextWeightOnDutySteeringUpdateTime = Time.GetTicksMsec();
    
    private IEnumerable<Player> AllPlayers => squadHome.Concat(squadAway);
    private List<Player> GetSpawnedSquad(Player.Country country) => country == teamHome ? squadHome : squadAway;
    public bool HasEveryoneArrivedAtResetPosition => playersThatArrivedAtResetPosition.Count == AllPlayers.Count();
    private Player.Country teamHome => GameManager.Instance.CurrentMatch.HomeTeam;
    private Player.Country teamAway => GameManager.Instance.CurrentMatch.AwayTeam;

    public override void _Ready()
    {
        kickOffs = GetNode<Node2D>("%KickOffs");
        spawns = GetNode<Node2D>("%Spawns");
        squadHome = SpawnPlayers(teamHome, goalHome);
        goalHome.Initialize(teamHome);
        
        var flippedSpawn = spawns.Scale;
        flippedSpawn.X = -1;
        spawns.Scale = flippedSpawn;

        var flippedKickOff = kickOffs.Scale;
        flippedKickOff.X = -1;
        kickOffs.Scale = flippedKickOff;
        
        squadAway = SpawnPlayers(teamAway, goalAway);
        goalAway.Initialize(teamAway);
        
        SetControlSchemesForPlayers();
        
        GameEvents.PlayerArrivedAtResetPosition += OnPlayerArrivedAtResetPosition;
        GameEvents.ImpactReceived += OnImpactReceived;
    }

    public override void _ExitTree()
    {
        GameEvents.PlayerArrivedAtResetPosition -= OnPlayerArrivedAtResetPosition;
        GameEvents.ImpactReceived -= OnImpactReceived;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Time.GetTicksMsec() >= nextWeightOnDutySteeringUpdateTime)
        {
            SetOnDutyWeights();
            nextWeightOnDutySteeringUpdateTime = Time.GetTicksMsec() + DurationWeightOnDutySteering;
        }
    }

    private List<Player> SpawnPlayers(Player.Country country, Goal ownGoal)
    {
        var playerNodes = new List<Player>();
        var players = DataLoader.GetSquad(country);
        var targetGoal = ownGoal == goalAway ? goalHome : goalAway;

        for (int i = 0; i < players.Count; i++)
        {
            Vector2 playerPosition = spawns.GetChild<Node2D>(i).GlobalPosition;
            var playerData = players[i];
            var kickOffPosition = playerPosition;
            if (i > 3)
            {
                kickOffPosition = kickOffs.GetChild<Node2D>(i - 4).GlobalPosition; // might be iffy
            }
            var player = SpawnPlayer(playerPosition, kickOffPosition, ball, ownGoal, targetGoal, playerData, country);
            playerNodes.Add(player);
            AddChild(player);
        }

        return playerNodes;
    }

    private Player SpawnPlayer(Vector2 playerPosition, Vector2 kickOffPosition, Ball playerBall, Goal ownGoal, Goal targetGoal,
        PlayerResource playerResource, Player.Country country)
    {
        var player = playerPrefab.Instantiate<Player>();
        player.Initialize(playerPosition, kickOffPosition, playerBall, ownGoal, targetGoal, playerResource, country);
        player.SwapRequested += OnPlayerSwapRequested;
        return player;
    }

    private void OnPlayerSwapRequested(Player requestingPlayer)
    {
        var squad = requestingPlayer.PlayerCountry == teamHome ? squadHome : squadAway;
        var closestCpuPlayer = squad
            .Where(p => p.Scheme == Player.ControlScheme.CPU && p.PlayerRole != Player.Role.Goalie)
            .MinBy(p => p.GlobalPosition.DistanceSquaredTo(ball.GlobalPosition));

        if (closestCpuPlayer is null ||
            closestCpuPlayer.GlobalPosition.DistanceSquaredTo(ball.GlobalPosition) >=
            requestingPlayer.GlobalPosition.DistanceSquaredTo(ball.GlobalPosition))
            return;
        
        var playerControlScheme = requestingPlayer.Scheme;
        requestingPlayer.SetControlScheme(Player.ControlScheme.CPU);
        closestCpuPlayer.SetControlScheme(playerControlScheme);

    }

    private void SetOnDutyWeights()
    {
        foreach (var squad in new[] { squadHome, squadAway })
        {
            var cpuPlayersByDistance = squad
                .Where(p => p.Scheme == Player.ControlScheme.CPU && p.PlayerRole != Player.Role.Goalie)
                .OrderBy(p => p.GlobalPosition.DistanceSquaredTo(ball.GlobalPosition))
                .ToList();
            
            for (int i = 0; i < cpuPlayersByDistance.Count; i++)
            {
                cpuPlayersByDistance[i].WeightOnDutySteering = 1 - Mathf.Ease(i / 10.0f, 0.1f);
            }
        }
    }
    
    private void OnPlayerArrivedAtResetPosition(Player player)
    {
        if (!playersThatArrivedAtResetPosition.Contains(player))
        {
            playersThatArrivedAtResetPosition.Add(player);
        }
        
        if (!HasEveryoneArrivedAtResetPosition) return;
        
        playersThatArrivedAtResetPosition.Clear();
        SetControlSchemesForPlayers();
        GameEvents.RaiseTeamIsReadyForKickOff();
    }
    
    private void SetControlSchemesForPlayers()
    {
        foreach (var player in AllPlayers)
        {
            player.SetControlScheme(Player.ControlScheme.CPU);
        }
        
        var game = GameManager.Instance;
        
        GetSpawnedSquad(game.P1Country)[5].SetControlScheme(Player.ControlScheme.P1);
        
        if (game.IsSinglePlayer) return;
        
        var p2Index = game.IsCoop ? 4 : 5;
        GetSpawnedSquad(game.P2Country.Value)[p2Index].SetControlScheme(Player.ControlScheme.P2);
    }
    
    private void OnImpactReceived(Vector2 impactPosition, bool isHighImpact)
    {
        var spark = GD.Load<PackedScene>(sparkPrefabPath).Instantiate<Sprite2D>();
        spark.GlobalPosition = impactPosition;
        AddChild(spark);
    }
}
