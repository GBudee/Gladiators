using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class Necromancer : CardScript
    {
        public override int CardDefID => 20;
        public override List<CardAbility> Abilities => new()
        {
            new NecromancerBattlecry()
        };
    }
    
    public class NecromancerBattlecry : CardAbility_NoTarget
    {
        public override AbilityType AbilityType => AbilityType.Battlecry;
        
        public override void Activate(GameState gameState, Entity source)
        {
            foreach (var entity in gameState.Entities.Where(x => 
                         x.Controller == source.Controller 
                         && x.CardType == CardType.Ally 
                         && x.IsInPlay() 
                         && x.ID != source.ID))
            {
                entity.Power += 1;
            }
        }
    }
}