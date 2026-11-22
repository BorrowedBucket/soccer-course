using Godot;

namespace Game.Characters.States;

public partial class PlayerState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Player.State nextState);

    protected Player player;
    protected AnimationPlayer animationPlayer;

    public void Setup(Player contextPlayer, AnimationPlayer contextAnimationPlayer)
    {
        player = contextPlayer;
        animationPlayer = contextAnimationPlayer;
    }
}
