using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class Disciple : CardScript
    {
        public override int CardDefID => 17;
        public override List<CardAbility> Abilities => new()
        {
            new DiscipleDeathrattle()
        };
    }
    
    public class DiscipleDeathrattle : CardAbility_RowTarget
    {
        public override AbilityType AbilityType => AbilityType.Deathrattle;
        
        public override IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source)
        {
            yield break;
        }
        
        public override void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone)
        {
            gameState.Summon(source, 29, zone, side);
        }
    }
}