using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class BoneWall : CardScript
    {
        public override int CardDefID => 25;
        public override List<CardAbility> Abilities => new()
        {
            new BoneWallMain()
        };
    }
    
    public class BoneWallMain : CardAbility_RowTarget
    {
        public override AbilityType AbilityType => AbilityType.Main;
        
        public override IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source)
        {
            return gameState.RowOrderForPlayer(source.Controller)
                .Where(x => x.side == source.Controller && !gameState.ZoneFull(x.zone, x.side, source));
        }
        
        public override void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone)
        {
            for (int i = 0; i < 3; i++)
            {
                gameState.Summon(source, 29, zone, side);
            }
        }
    }
}