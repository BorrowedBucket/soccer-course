using Godot;
using System;
using System.Collections.Generic;

namespace Game.Managers.States;

public class GameStateFactory
{
    private readonly Dictionary<GameManager.State, Func<GameState>> states = new();
    
    public GameStateFactory()
    {
        states.Add(GameManager.State.InPlay, () => new GameStateInPlay());
        states.Add(GameManager.State.Scored, () => new GameStateScored());
        states.Add(GameManager.State.Overtime, () => new GameStateOvertime());
        states.Add(GameManager.State.Reset, () => new GameStateReset());
        states.Add(GameManager.State.GameOver, () => new GameStateGameOver());
        // states.Add(GameManager.State.Kickoff, () => new GameStateKickoff());
    }
    
    public GameState CreateState(GameManager.State state)
    {
        if (!states.TryGetValue(state, out var createState))
        {
            throw new KeyNotFoundException(
                $"No game state is registered for {state}.");
        }
        
        return createState();
    }
}