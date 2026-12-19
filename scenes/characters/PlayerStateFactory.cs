using System;
using System.Collections.Generic;

namespace Game.Characters.States;

public class PlayerStateFactory
{
    private readonly Dictionary<Player.State, Func<PlayerState>> states = new();

    public PlayerStateFactory()
    {
        states.Add(Player.State.Moving, () => new PlayerStateMoving());
        states.Add(Player.State.Passing, () => new PlayerStatePassing());
        states.Add(Player.State.Tackling, () => new PlayerStateTackling());
        states.Add(Player.State.Recovering, () => new PlayerStateRecovering());
        states.Add(Player.State.PreppingShot, () => new PlayerStatePreppingShot());
        states.Add(Player.State.Shooting, () => new PlayerStateShooting());
        states.Add(Player.State.BicycleKick, () => new PlayerStateBicycleKick());
        states.Add(Player.State.VolleyKick, () => new PlayerStateVolleyKick());
        states.Add(Player.State.Header, () => new PlayerStateHeader());
        states.Add(Player.State.ChestControl, () => new PlayerStateChestControl());
        states.Add(Player.State.Hurt, () => new PlayerStateHurt());
        states.Add(Player.State.Diving, () => new PlayerStateDiving());
        states.Add(Player.State.Celebrating, () => new PlayerStateCelebrating());
        states.Add(Player.State.Mourning, () => new PlayerStateMourning());
        states.Add(Player.State.Resetting, () => new PlayerStateResetting());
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
