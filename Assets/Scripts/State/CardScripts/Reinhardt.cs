using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class Reinhardt : CardScript
    {
        public override int CardDefID => 10;
        public override List<CardAbility> Abilities => new()
        {
            new ReinhardtTrigger()
        };
    }
    
    public class ReinhardtTrigger : CardAbility_NoTarget
    {
        public override AbilityType AbilityType => AbilityType.Trigger_OnMove;
        
        public override void Activate(GameState gameState, Entity source)
        {
            source.SetTag(Tag.Barrier, 1);
        }
    }
}