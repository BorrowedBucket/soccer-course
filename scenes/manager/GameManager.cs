using Godot;
using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Managers.States;

namespace Game.Managers;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    private const int GameDurationSeconds = 2 * 60;
    private const float ImpactPauseDuration = 100f;
    public float TimeLeft { get; private set; }

    public Player.Country P1Country { get; private set; } = Player.Country.France;
    public Player.Country? P2Country { get; private set; } = null;
    private readonly Dictionary<Player.Country, int> score = new();
    private Player.Country homeTeam = Player.Country.France;
    private Player.Country awayTeam = Player.Country.USA;
    private ulong timeSincePaused;
    
    private GameState currentState;
    private GameStateFactory stateFactory = new();
    
    public enum State
    {
        InPlay,
        Scored,
        Reset,
        KickOff,
        Overtime,
        GameOver
    }
    
    public int GetScore(Player.Country country) => score[country];
    public void TickClock(float delta) => TimeLeft = Math.Max(0, TimeLeft - delta);

    public Player.Country HomeTeam => homeTeam;
    public Player.Country AwayTeam => awayTeam;
    public bool IsSinglePlayer => P2Country is null;
    public bool IsCoop => P2Country == P1Country;
    public bool IsGameTied => score[homeTeam] == score[awayTeam];
    public bool IsTimeUp => TimeLeft <= 0;
    public bool HasAnyoneScored => score[homeTeam] > 0 || score[awayTeam] > 0;

    public override void _EnterTree()
    {
        Instance = this;
    }
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        
        GameEvents.ImpactReceived += OnImpactReceived;
        
        SwitchState(State.Reset);
    }

    public override void _Process(double delta)
    {
        if (GetTree().Paused && Time.GetTicksMsec() - timeSincePaused >= ImpactPauseDuration)
        {
            GetTree().Paused = false;
        }
    }

    public void SwitchState(State state, GameStateData stateData = null)
    {
        currentState?.QueueFree();
        
        currentState = stateFactory.CreateState(state);
        currentState.Setup(this, stateData);
        currentState.StateTransitionRequested += SwitchState;
        currentState.Name = "GameState" + state;
        CallDeferred("add_child", currentState);
    }
    
    public void StartGame()
    {
        TimeLeft = GameDurationSeconds;
        score[homeTeam] = 0;
        score[awayTeam] = 0;
        SwitchState(State.KickOff);
    }
    
    public void SetPlayerCountries(Player.Country p1Country, Player.Country? p2Country)
    {
        P1Country = p1Country;
        P2Country = p2Country;
    }
    
    public void SetTeams(Player.Country home, Player.Country away)
    {
        homeTeam = home;
        awayTeam = away;

        score.Clear();
        score[homeTeam] = 0;
        score[awayTeam] = 0;
    }

    public void AddGoalAgainst(Player.Country concedingTeam)
    {
        var scoringTeam = concedingTeam == homeTeam ? awayTeam : homeTeam;
        score[scoringTeam]++;
        
        GameEvents.RaiseScoreUpdated();
    }
    
    public Player.Country GetLeadingTeam()
    {
        System.Diagnostics.Debug.Assert(
            score[homeTeam] != score[awayTeam],
            "GetLeadingTeam called when the game is tied."); 
        
        return score[homeTeam] > score[awayTeam] ? homeTeam : awayTeam;
    }
    
    // public void SetPlayerCountry(Player.ControlScheme controlScheme, Player.Country country)
    // {
    //     switch (controlScheme)
    //     {
    //         case Player.ControlScheme.P1:
    //             P1Country = country;
    //             break;
    //         case Player.ControlScheme.P2:
    //             P2Country = country;
    //             break;
    //         default:
    //             GD.PushError($"{controlScheme} can't choose a country.");
    //             break;
    //     }
    // }
    
    private void OnImpactReceived(Vector2 impactPosition, bool isHighImpact)
    {
        if (isHighImpact)
        {
            timeSincePaused = Time.GetTicksMsec();
            GetTree().Paused = true;
        }
    }
}
