using System;
using System.Collections.Generic;
using Godot;

namespace Game.Characters.States;

public class PlayerStateFactory
{
    private readonly Dictionary<Player.State, Func<PlayerState>> states = new();

    public PlayerStateFactory()
    {
        states.Add(Player.State.Moving, () => new PlayerStateMoving());
        states.Add(Player.State.Tackling, () => new PlayerStateTackling());
        states.Add(Player.State.Recovering, () => new PlayerStateRecovering());
    }

    public PlayerState Create(Player.State state)
    {
        if (!states.TryGetValue(state, out var createState))
        {
            throw new KeyNotFoundException(
                $"No player state is registered for {state}.");
        }

        return createState();
    }
}
