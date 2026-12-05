using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateData : RefCounted
{
    public Vector2 ShotDirection { get; private set; }
    public float ShotPower { get; private set; }

    public sealed class Builder
    {
        private Vector2 shotDirection;
        private float shotPower;

        public Builder WithShotDirection(Vector2 direction)
        {
            shotDirection = direction;
            return this;
        }

        public Builder WithShotPower(float power)
        {
            shotPower = power;
            return this;
        }

        public PlayerStateData Build()
        {
            return new PlayerStateData
            {
                ShotDirection = shotDirection,
                ShotPower = shotPower
            };
        }
    }
}
