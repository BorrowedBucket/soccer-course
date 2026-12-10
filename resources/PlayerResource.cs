using Godot;
using Game.Characters;

namespace Game.Resources;

[GlobalClass]
public partial class PlayerResource : Resource
{
    [Export] public string FullName { get; private set; }
    [Export] public Player.SkinColor SkinColor { get; private set; }
    [Export] public Player.Role Role { get; private set; }
    [Export] public float Speed { get; private set; }
    [Export] public float Power { get; private set; }

    public PlayerResource() { }
    
    public PlayerResource(string playerFullName, Player.SkinColor playerSkinColor, Player.Role playerRole, float playerSpeed, float playerPower)
    {
        FullName = playerFullName;
        SkinColor = playerSkinColor;
        Role = playerRole;
        Speed = playerSpeed;
        Power = playerPower;
    }
}
