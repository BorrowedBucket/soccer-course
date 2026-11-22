using Godot;

namespace Game.Characters.Player;

public partial class Player : CharacterBody2D
{
    // Export variables
    [Export] private float speed;

    // Node variables
    private AnimationPlayer animationPlayer;
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");

    }

    public override void _Process(double delta)
    {
        var direction = Input.GetVector("p1_left", "p1_right", "p1_up", "p1_down");

        Velocity = direction * speed;
        

        if (Velocity.Length() > 0)
        {
            animationPlayer.Play("run");
        }
        else
        {
            animationPlayer.Play("idle");
        }

        MoveAndSlide();
    }
}
