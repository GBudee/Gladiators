using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class Lilith : CardScript
    {
        public override int CardDefID => 15;
        public override List<CardAbility> Abilities => new()
        {
            new LilithMain()
        };
    }
    
    public class LilithMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;

        private const int MANA_COST = 1;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            if (gameState.GetMana(source.Controller) < MANA_COST) return new List<int>();
            var me = source.Controller;
            return gameState.Entities
                .Where(x => x.Controller == me && x.IsInPlay() && x.CardType == CardType.Ally && x.ID != source.ID)
                .Select(x => x.ID);
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.SetMana(source.Controller, gameState.GetMana(source.Controller) - MANA_COST);
            gameState.AddPacket(new Anim { Buff = false, Source = source.ID, EntityTarget = target.ID });
            gameState.EvalDeath(target, forced: true);
            gameState.DrawCards(1, source.Controller);
        }
    }
}