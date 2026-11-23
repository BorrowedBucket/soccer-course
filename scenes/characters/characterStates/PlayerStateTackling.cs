using Godot;

namespace Game.Characters.States;

public partial class PlayerStateTackling : PlayerState
{
    private const float DurationTackle = 200;
    private ulong timeStartTackle = Time.GetTicksMsec();

    public override void _EnterTree()
    {
        animationPlayer.Play("tackle");
        timeStartTackle = Time.GetTicksMsec();
    }

    public override void _Process(double delta)
    {
        if (Time.GetTicksMsec() - timeStartTackle > DurationTackle)
        {
            EmitSignalStateTransitionRequested(Player.State.Recovering);
        }
    }
}
