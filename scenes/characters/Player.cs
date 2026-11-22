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
    
    // Enums
    public enum ControlScheme
    {
        CPU,
        P1,
        P2
    }
    
    public override void _Ready()
    {
        animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");

    }

    public override void _Process(double delta)
    {
        if (controlScheme == ControlScheme.CPU) return;
        
        HandleHumanMovement();
        SetMovementAnimation();
        MoveAndSlide();
    }
    
    private void HandleHumanMovement()
    {
        var direction = KeyUtils.GetInputVector(controlScheme);
        Velocity = direction * speed;
    }

    private void SetMovementAnimation()
    {
        if (Velocity.Length() > 0)
        {
            animationPlayer.Play("run");
        }
        else
        {
            animationPlayer.Play("idle");
        }
    }
}
