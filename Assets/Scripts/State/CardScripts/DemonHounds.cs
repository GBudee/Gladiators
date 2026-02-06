using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class DemonHounds : CardScript
    {
        public override int CardDefID => 19;
        public override List<CardAbility> Abilities => new()
        {
            new DemonHoundsBattlecry()
        };
    }
    
    public class DemonHoundsBattlecry : CardAbility_NoTarget
    {
        public override AbilityType AbilityType => AbilityType.Battlecry;
        
        public override void Activate(GameState gameState, Entity source)
        {
            var duplicate = gameState.Summon(source, 19, source.Zone, source.Side);
            if (duplicate != null) duplicate.SetTag(Tag.DieAtTurnEnd, 1);
        }
    }
}