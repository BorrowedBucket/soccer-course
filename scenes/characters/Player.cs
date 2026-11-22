using Game.Utils;
using Godot;

namespace Game.Characters;

public partial class Player : CharacterBody2D
{
    // Export variables
    [Export] private float speed;
    [Export] private ControlScheme controlScheme;

    // Node variables
    private AnimationPlayer animationPlayer;
    private Sprite2D playerSprite;
    
    // Variables
    private Vector2 heading = Vector2.Right;
    
    // Enums
    public enum ControlScheme
    {
        P1,
        P2,
        CPU
    }
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        playerSprite = GetNode<Sprite2D>("%PlayerSprite");
    }

    public override void _Process(double delta)
    {
        switch (controlScheme)
        {
            case ControlScheme.P1:
            case ControlScheme.P2:
                HandleHumanMovement();
                break;
            case ControlScheme.CPU:
                Velocity = Vector2.Zero; // temp 
                break;
        }
        
        SetMovementAnimation();
        SetHeading();
        FlipSprite();
        MoveAndSlide();
    }
    
    private void HandleHumanMovement()
    {
        var direction = KeyUtils.GetInputVector(controlScheme);
        Velocity = direction * speed;
    }

    private void SetMovementAnimation()
    {
        var animation = Velocity != Vector2.Zero ? "run" : "idle";
        animationPlayer.Play(animation);
    }

    private void SetHeading()
    {
        if (Velocity.X > 0)
        {
            heading = Vector2.Right;
        }
        else if (Velocity.X < 0)
        {
            heading = Vector2.Left;
        }
    }
    
    private void FlipSprite()
    {
        playerSprite.FlipH = heading == Vector2.Left;
    }
}
