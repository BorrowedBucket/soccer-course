using Godot;
using System;

namespace Game.Screens;

public partial class ScreenData : RefCounted
{
    public Tournament Tournament { get; private set; }
    
    public sealed class Builder
    {
        private Tournament tournament;
        
        public Builder WithTournament(Tournament contextTournament)
        {
            tournament = contextTournament;
            return this;
        }
        
        public ScreenData Build()
        {
            
            return new ScreenData()
            {
                Tournament = tournament
            };
        }
    }
}
