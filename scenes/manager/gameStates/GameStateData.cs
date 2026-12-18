using Godot;
using System;
using Game.Characters;

namespace Game.Managers.States;

public partial class GameStateData : RefCounted
{
    public Player.Country ConcedingTeam;
    
    public sealed class Builder
    {
        private Player.Country concedingTeam;
        
        public Builder WithConcedingTeam(Player.Country team)
        {
            concedingTeam = team;
            return this;
        }
        
        public GameStateData Build()
        {
            return new GameStateData
            {
                ConcedingTeam = concedingTeam
            };
        }
    }
}
