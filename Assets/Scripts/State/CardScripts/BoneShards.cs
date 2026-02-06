using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class BoneShards : CardScript
    {
        public override int CardDefID => 27;
        public override List<CardAbility> Abilities => new()
        {
            new BoneShardsMain()
        };
    }
    
    public class BoneShardsMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            return gameState.Entities
                .Where(x => x.IsInPlay())
                .Select(x => x.ID);
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.AddPacket(new Anim { Buff = false, Source = source.ID, EntityTarget = target.ID });
            gameState.DealDamage(target, 2);
            gameState.EvalDeath(target);
        }
    }
}