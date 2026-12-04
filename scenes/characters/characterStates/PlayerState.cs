using Godot;

namespace Game.Characters.States;

public partial class PlayerState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(Player.State nextState, PlayerStateData stateData);

    protected Player player;
    protected AnimationPlayer animationPlayer;
    protected PlayerStateData stateData;

    public void Setup(Player contextPlayer, PlayerStateData contextData, AnimationPlayer contextAnimationPlayer)
    {
        player = contextPlayer;
        animationPlayer = contextAnimationPlayer;
        stateData = contextData;
    }

    public virtual void TransitionState(Player.State nextState, PlayerStateData stateData = null)
    {
        EmitSignalStateTransitionRequested(nextState, stateData);
    }

    public virtual void OnAnimationComplete()
    {
        // Override it
    }
        
}
