using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using State.CardScripts;

namespace State
{
    public class Card : Entity
    {
        // State
        private CardDef _def;
        public CardDef Def => _def ??= Service.DefLookup.GetCardDef(GetTag(Tag.CardDef));
        public List<CardAbility> Abilities => Def.Script?.Abilities ?? new();
        
        // Constructors
        public Card(int entityID, int defID, GameState.AddPacketAction addPacket = null) : base(entityID, addPacket)
        {
            SetTag(Tag.CardDef, defID);
            CardType = Def.CardType;
            Cost = Def.Cost;
            Power = Def.Power;
            Armor = Def.Armor;
            foreach (var tag in Def.Tags) SetTag((Tag)tag, 1);
        }
    }
}