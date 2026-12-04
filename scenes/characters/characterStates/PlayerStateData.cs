using Godot;
using System;

namespace Game.Characters.States;

public partial class PlayerStateData : RefCounted
{
    public Vector2 ShotDirection;
    public float ShotPower;
}
