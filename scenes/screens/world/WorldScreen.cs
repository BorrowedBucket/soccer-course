using Godot;
using System;
using Game.Managers;

namespace Game.Screens;

public partial class WorldScreen : Screen
{
    public override void _EnterTree()
    {
        base._EnterTree();
        GameManager.Instance.StartGame();
    }
}
