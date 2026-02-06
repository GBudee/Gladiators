using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class JumpPack : CardScript
    {
        public override int CardDefID => 12;
        public override List<CardAbility> Abilities => new()
        {
            new JumpPackMain()
        };
    }
    
    public class JumpPackMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            var me = source.Controller;
            return gameState.Entities
                .Where(x => x.Controller == me && x.IsInPlay() && x.CardType == CardType.Hero)
                .Select(x => x.ID);
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.AddPacket(new Anim { Buff = true, Source = source.ID, EntityTarget = target.ID });
            target.Power += 3;
            target.SetTag(Tag.Reach, 1);
            target.SetTag(Tag.ReachExpires, 1);
        }
    }
}