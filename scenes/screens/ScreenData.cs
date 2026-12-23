using Godot;
using System;

namespace Game.Screens;

public partial class ScreenData : RefCounted
{
    public sealed class Builder
    {
        public ScreenData Build()
        {
            return new ScreenData();
        }
    }
}
