using Godot;
using System;

namespace Game.Balls.States;

public partial class BallStateData : RefCounted
{
    public float LockDuration { get; private set; }
    
    public sealed class Builder
    {
        private float lockDuration;
        
        public Builder WithLockDuration(float duration)
        {
            lockDuration = duration;
            return this;
        }
        
        public BallStateData Build()
        {
            return new BallStateData    
            {
                LockDuration = lockDuration
            };
        }
    }
    
}
