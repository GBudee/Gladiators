using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class Duriel : CardScript
    {
        public override int CardDefID => 22;
        public override List<CardAbility> Abilities => new()
        {
            new DurielMain()
        };
    }
    
    public class DurielMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            var me = source.Controller;
            return gameState.Entities
                .Where(x => x.Controller == me && x.IsInPlay() && x.CardType == CardType.Ally && x.ID != source.ID)
                .Select(x => x.ID);
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.AddPacket(new Anim { Buff = false, Source = source.ID, EntityTarget = target.ID });
            gameState.EvalDeath(target, forced: true);
            source.Power += 3;
        }
    }
}