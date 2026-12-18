using Godot;
using System;

namespace Game.Managers.States;

public partial class GameState : Node
{
    [Signal] public delegate void StateTransitionRequestedEventHandler(GameManager.State state, GameStateData data);
    
    protected GameManager gameManager { get; private set; }
    protected GameStateData stateData { get; private set; }
    
    public void Setup(GameManager contextGameManager, GameStateData contextStateData)
    {
        gameManager = contextGameManager;
        stateData = contextStateData;
    }
    
    public virtual void TransitionState(GameManager.State nextState, GameStateData stateData = null)
    {
        EmitSignalStateTransitionRequested(nextState, stateData);
    }
}
