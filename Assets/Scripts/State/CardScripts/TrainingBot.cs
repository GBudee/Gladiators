using System.Collections.Generic;
using System.Linq;

namespace State.CardScripts
{
    public class TrainingBot : CardScript
    {
        public override int CardDefID => 3;
        public override List<CardAbility> Abilities => new()
        {
            new TrainingBotBattlecry()
        };
    }
    
    public class TrainingBotBattlecry : CardAbility_NoTarget
    {
        public override AbilityType AbilityType => AbilityType.Battlecry;
        
        public override void Activate(GameState gameState, Entity source)
        {
            gameState.DrawCards(1, source.Controller);
        }
    }
}