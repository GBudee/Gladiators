using System.Collections.Generic;

namespace State.CardScripts
{
    public abstract class CardScript
    {
        // ReSharper disable once PublicConstructorInAbstractClass
        public CardScript(){} // Required to init with Activator
        
        public abstract int CardDefID { get; }
        public abstract List<CardAbility> Abilities { get; }
    }
    
    public enum AbilityType { Invalid, Main, Battlecry, Deathrattle, Trigger_OnMove }
    public enum TargetingType { Invalid, None, Entity, Zone }
    
    public abstract class CardAbility
    {
        public abstract AbilityType AbilityType { get; }
        public abstract TargetingType TargetingType { get; }
    }
    
    public abstract class CardAbility_NoTarget : CardAbility
    {
        public override TargetingType TargetingType => TargetingType.Entity;
        
        public abstract void Activate(GameState gameState, Entity source);
    }

    public abstract class CardAbility_EntityTarget : CardAbility
    {
        public override TargetingType TargetingType => TargetingType.Entity;
        
        public abstract IEnumerable<int> GetEntityTargets(GameState gameState, Entity source);
        public abstract void Activate_EntityTarget(GameState gameState, Entity source, Entity target);
    }
    
    public abstract class CardAbility_RowTarget : CardAbility
    {
        public override TargetingType TargetingType => TargetingType.Entity;
        
        public abstract IEnumerable<(Zone, PlayerIndex)> GetRowTargets(GameState gameState, Entity source);
        public abstract void Activate_RowTarget(GameState gameState, Entity source, PlayerIndex side, Zone zone);
    }
}