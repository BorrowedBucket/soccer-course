using Godot;
using System;

namespace Game.Screens;

public partial class BracketFlag : TextureRect
{
    private Label scoreLabel;
    private TextureRect border;

    public override void _Ready()
    {
        scoreLabel = GetNode<Label>("%ScoreLabel");
        border = GetNode<TextureRect>("%Border");
    }
    
    public void SetAsCurrentTeam()
    {
        border.Visible = true;
    }

    public void SetAsWinningTeam(string score)
    {
        scoreLabel.Text = score;
        scoreLabel.Visible = true;
        border.Visible = false;
    }

    public void SetAsLosingTeam()
    {
        Modulate = new Color(.2f, .2f, .2f, 1.0f);
        border.Visible = false;
    }
}
