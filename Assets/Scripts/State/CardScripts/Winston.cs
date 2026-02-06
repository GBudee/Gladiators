using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class Winston : CardScript
    {
        public override int CardDefID => 1;
        public override List<CardAbility> Abilities => new()
        {
            new WinstonMain()
        };
    }
    
    public class WinstonMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;

        private const int MANA_COST = 2;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            if (gameState.GetMana(source.Controller) >= MANA_COST)
                yield return source.ID;
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.SetMana(source.Controller, gameState.GetMana(source.Controller) - MANA_COST);
            gameState.AddPacket(new Anim { Buff = true, Source = source.ID, EntityTarget = target.ID });
            target.Power += 1;
        }
    }
}