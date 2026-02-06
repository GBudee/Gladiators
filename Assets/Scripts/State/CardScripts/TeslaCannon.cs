using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class TeslaCannon : CardScript
    {
        public override int CardDefID => 13;
        public override List<CardAbility> Abilities => new()
        {
            new TeslaCannonMain()
        };
    }
    
    public class TeslaCannonMain : CardAbility_RowTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;

        public override IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source)
        {
            return gameState.RowOrderForPlayer(source.Controller)
                .Where(x => gameState.EntitiesInZone(x.zone, x.side).Any(y => y.Controller != source.Controller));
        }
        
        public override void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone)
        {
            foreach (var entity in gameState.EntitiesInZone(zone, side))
                if (entity.Controller != source.Controller)
                {
                    entity.SetTag(Tag.Stunned, 1);
                    gameState.DealDamage(entity, 1);
                    gameState.EvalDeath(entity);
                }
        }
    }
}