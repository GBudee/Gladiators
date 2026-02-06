using System.Collections.Generic;
using System.Linq;
using State.Packet;

namespace State.CardScripts
{
    public class SkeletonSummoner : CardScript
    {
        public override int CardDefID => 18;
        public override List<CardAbility> Abilities => new()
        {
            new SkeletonSummonerMain()
        };
    }
    
    public class SkeletonSummonerMain : CardAbility_EntityTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;

        private const int MANA_COST = 1;
        
        public override IEnumerable<int> GetEntityTargets(GameState gameState, Entity source)
        {
            if (gameState.GetMana(source.Controller) >= MANA_COST && !gameState.ZoneFull(source.Zone, source.Side))
                yield return source.ID;
        }
        
        public override void Activate_EntityTarget(GameState gameState, Entity source, Entity target)
        {
            gameState.SetMana(source.Controller, gameState.GetMana(source.Controller) - MANA_COST);
            gameState.Summon(source, 29, source.Zone, source.Side);
        }
    }
}