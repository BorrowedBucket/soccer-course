using Game.Utils;
using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStatePreppingShot : PlayerState
{
    private const float MaximumDurationBonus = 1000.0f;
    private const float EaseRewardFactor = 2.0f;

    private Vector2 shotDirection = Vector2.Zero;
    private ulong timeStartShot = Time.GetTicksMsec();
    
    public override bool CanPass => true;
    
    public override void _EnterTree()
    {
        animationPlayer.Play("prep_kick");
        player.Velocity = Vector2.Zero;
        timeStartShot = Time.GetTicksMsec();
    }

    public override void _Process(double delta)
    {
        shotDirection += KeyUtils.GetInputVector(player.Scheme) * (float)delta;
        
        if (KeyUtils.IsActionJustReleased(player.Scheme, KeyUtils.InputAction.Shoot))
        {
            var durationPressed = Math.Clamp(Time.GetTicksMsec() - timeStartShot, 0.0, MaximumDurationBonus);
            var easeTime = durationPressed / MaximumDurationBonus;
            var bonus = Mathf.Ease(easeTime, EaseRewardFactor);
            var shotPower = player.Power * (1 + bonus);

            shotDirection = shotDirection == Vector2.Zero
                ? player.Heading
                : shotDirection.Normalized();

            var stateData = new PlayerStateData.Builder()
                .WithShotDirection(shotDirection)
                .WithShotPower((float)shotPower)
                .Build();
            TransitionState(Player.State.Shooting, stateData);
        }
    }
}
