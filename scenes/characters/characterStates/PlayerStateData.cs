using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateData : RefCounted
{
    public Vector2 ShotDirection { get; private set; }
    public float ShotPower { get; private set; }
    public Vector2 HurtDirection { get; private set; }
    public Player PassTarget { get; private set; }

    public sealed class Builder
    {
        private Vector2 shotDirection;
        private float shotPower;
        private Vector2 hurtDirection;
        private Player passTarget;
        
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
        
        public Builder WithHurtDirection(Vector2 direction)
        {
            hurtDirection = direction;
            return this;
        }
        
        public Builder WithPassTarget(Player target)
        {
            passTarget = target;
            return this;
        }

        public PlayerStateData Build()
        {
            return new PlayerStateData
            {
                ShotDirection = shotDirection,
                ShotPower = shotPower,
                HurtDirection = hurtDirection,
                PassTarget = passTarget
            };
        }
    }
}
