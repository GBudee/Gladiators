using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class BoneArmor : CardScript
    {
        public override int CardDefID => 26;
        public override List<CardAbility> Abilities => new()
        {
            new BoneArmorMain()
        };
    }
    
    public class BoneArmorMain : CardAbility_RowTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source)
        {
            return gameState.RowOrderForPlayer(source.Controller)
                .Where(x => gameState.EntitiesInZone(x.zone, x.side).Any(x => x.CardType == CardType.Ally));
        }
        
        public override void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone)
        {
            foreach (var entity in gameState.EntitiesInZone(zone, side))
                if (entity.CardType == CardType.Ally)
                {
                    entity.Power += 2;
                }
        }
    }
}