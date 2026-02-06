using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class Enrage : CardScript
    {
        public override int CardDefID => 11;
        public override List<CardAbility> Abilities => new()
        {
            new EnrageMain()
        };
    }
    
    public class EnrageMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            var me = source.Controller;
            return gameState.Entities
                .Where(x => x.Controller == me && x.IsInPlay() && x.CardType == CardType.Ally)
                .Select(x => x.ID);
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.AddPacket(new Anim { Buff = true, Source = source.ID, EntityTarget = target.ID });
            target.Power += 2;
        }
    }
}