using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class ProjectionBarrier : CardScript
    {
        public override int CardDefID => 14;
        public override List<CardAbility> Abilities => new()
        {
            new ProjectionBarrierMain()
        };
    }
    
    public class ProjectionBarrierMain : CardAbility_RowTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;

        public override IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source)
        {
            return gameState.RowOrderForPlayer(source.Controller)
                .Where(x => gameState.EntitiesInZone(x.zone, x.side).Any(x => x.Controller == source.Controller));
        }
        
        public override void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone)
        {
            int cardsToDraw = 0;
            foreach (var entity in gameState.EntitiesInZone(zone, side))
                if (entity.Controller == source.Controller)
                    if (entity.GetTag(Tag.Barrier) == 0)
                    {
                        entity.SetTag(Tag.Barrier, 1);
                        cardsToDraw++;
                    }
            
            gameState.DrawCards(cardsToDraw, source.Controller);
        }
    }
}