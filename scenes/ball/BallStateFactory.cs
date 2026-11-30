using System;
using System.Collections.Generic;

namespace Game.Balls.States;

public class BallStateFactory
{
    private readonly Dictionary<Ball.State, Func<BallState>> states = new();

    public BallStateFactory()
    {
        states.Add(Ball.State.Carried, () => new BallStateCarried());
        states.Add(Ball.State.Freeform, () => new BallStateFreeform());
        states.Add(Ball.State.Shot, () => new BallStateFreeform());
    }

    public BallState Create(Ball.State state)
    {
        if (!states.TryGetValue(state, out var createState))
        {
            throw new KeyNotFoundException(
                $"No ball state is registered for {state}.");
        }

        return createState();
    }
        
}