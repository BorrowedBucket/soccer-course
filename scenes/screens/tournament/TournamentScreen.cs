using System;
using System.Collections.Generic;
using System.Linq;
using Game.Characters;
using Game.Managers;
using Game.Sounds;
using Game.Utils;
using Godot;

namespace Game.Screens;

public partial class TournamentScreen : Screen
{
    private VBoxContainer quarterFinalLeftContainer;
    private VBoxContainer quarterFinalRightContainer;
    private VBoxContainer semiFinalLeftContainer;
    private VBoxContainer semiFinalRightContainer;
    private VBoxContainer finalLeftContainer;
    private VBoxContainer finalRightContainer;
    private Control winnerContainer;
    private TextureRect stageTexture;

    private Dictionary<Tournament.Stage, List<Control>> flagContainers = new();

    private Tournament tournament = null;
    private Player.Country p1Country => GameManager.Instance.P1Country;
    
    private readonly Dictionary<Tournament.Stage, Texture2D> stageTextures = new()
    {
        { Tournament.Stage.QuarterFinals, GD.Load<Texture2D>("res://assets/art/ui/teamselection/quarters-label.png") },
        { Tournament.Stage.SemiFinals, GD.Load<Texture2D>("res://assets/art/ui/teamselection/semis-label.png") },
        { Tournament.Stage.Finals, GD.Load<Texture2D>("res://assets/art/ui/teamselection/finals-label.png") },
        { Tournament.Stage.Completed, GD.Load<Texture2D>("res://assets/art/ui/teamselection/winner-label.png") }
    };
    

    public override void _Ready()
    {
        quarterFinalLeftContainer = GetNode<VBoxContainer>("%QuarterFinalLeftContainer");
        quarterFinalRightContainer = GetNode<VBoxContainer>("%QuarterFinalRightContainer");
        semiFinalLeftContainer = GetNode<VBoxContainer>("%SemiFinalLeftContainer");
        semiFinalRightContainer = GetNode<VBoxContainer>("%SemiFinalRightContainer");
        finalLeftContainer = GetNode<VBoxContainer>("%FinalLeftContainer");
        finalRightContainer = GetNode<VBoxContainer>("%FinalRightContainer");
        winnerContainer = GetNode<Control>("%WinnerContainer");
        stageTexture = GetNode<TextureRect>("%StageTexture");
        
        flagContainers[Tournament.Stage.QuarterFinals] = new List<Control> { quarterFinalLeftContainer, quarterFinalRightContainer };
        flagContainers[Tournament.Stage.SemiFinals] = new List<Control> { semiFinalLeftContainer, semiFinalRightContainer };
        flagContainers[Tournament.Stage.Finals] = new List<Control> { finalLeftContainer, finalRightContainer };
        flagContainers[Tournament.Stage.Completed] = new List<Control> { winnerContainer };

        tournament = ScreenData.Tournament;
        if (tournament.CurrentStage == Tournament.Stage.Completed)
        {
            MusicPlayer.Instance.PlayMusic(MusicPlayer.Music.Win);
        }
        
        RefreshBrackets();
    }
    
    public override void _Process(double delta)
    {
        if (KeyUtils.IsActionJustPressed(Player.ControlScheme.P1, KeyUtils.InputAction.Shoot))
        {
            if (tournament.CurrentStage < Tournament.Stage.Completed)
            {
                var data = new ScreenData.Builder()
                    .WithTournament(tournament)
                    .Build();
                TransitionScreen(SoccerGame.ScreenState.Match, data);
            }
            else
            {
                TransitionScreen(SoccerGame.ScreenState.MainMenu);
            }
            SoundPlayer.Instance.PlaySound(SoundPlayer.Sound.UISelect);
        }
    }

    private void RefreshBrackets()
    {
        for (var stage = Tournament.Stage.QuarterFinals; stage <= tournament.CurrentStage; stage++)
        {
            RefreshBracketStage(stage);
        }
    }

    private void RefreshBracketStage(Tournament.Stage stage)
    {
        var flagNodes = GetFlagNodesForStage(stage);
        stageTexture.Texture = stageTextures[stage];
        if (stage < Tournament.Stage.Completed)
        {
            var matches = tournament.Matches[stage];
            System.Diagnostics.Debug.Assert(flagNodes.Count == matches.Count * 2,
                $"Expected {matches.Count * 2} flag nodes for stage {stage}, but found {flagNodes.Count}.");
            for (int i = 0; i < matches.Count; i++)
            {
                var currentMatch = matches[i];
                var homeFlagNode = flagNodes[i * 2];
                var awayFlagNode = flagNodes[i * 2 + 1];
                homeFlagNode.Texture = FlagHelper.GetFlagTexture(currentMatch.HomeTeam);
                awayFlagNode.Texture = FlagHelper.GetFlagTexture(currentMatch.AwayTeam);
                if (currentMatch.Winner.HasValue)
                {
                    var winnerFlagNode = currentMatch.Winner.Value == currentMatch.HomeTeam
                        ? homeFlagNode
                        : awayFlagNode;
                    var loserFlagNode = currentMatch.Winner.Value == currentMatch.HomeTeam
                        ? awayFlagNode
                        : homeFlagNode;
                    winnerFlagNode.SetAsWinningTeam(currentMatch.FinalScore);
                    loserFlagNode.SetAsLosingTeam();
                }
                else if (stage == tournament.CurrentStage &&
                         (currentMatch.HomeTeam == p1Country || currentMatch.AwayTeam == p1Country))
                {
                    var playerFlagNode = currentMatch.HomeTeam == p1Country ? homeFlagNode : awayFlagNode;
                    playerFlagNode.SetAsCurrentTeam();
                    GameManager.Instance.CurrentMatch = currentMatch;
                }
            }
        }
        else
        {
            var winnerFlagNode = flagNodes[0];
            winnerFlagNode.Texture = FlagHelper.GetFlagTexture(tournament.Winner);
        }
    }

    private List<BracketFlag> GetFlagNodesForStage(Tournament.Stage stage)
    {
        var flagNodes = new List<BracketFlag>();
        foreach (var container in flagContainers[stage])
        {
            flagNodes.AddRange(container.GetChildren().OfType<BracketFlag>());
        }

        return flagNodes;
    }
}
