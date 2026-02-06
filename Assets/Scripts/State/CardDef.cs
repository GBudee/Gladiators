using System.Collections.Generic;
using State.CardScripts;
using UnityEngine;

namespace State
{
    public class CardDef
    {
        public readonly int ID;
        public readonly CardType CardType;
        public readonly string Name;
        public readonly int Cost;
        public readonly int Power;
        public readonly int Armor;
        public readonly string Description;
        public readonly List<int> Tags;
        public readonly string SpriteName;
        
        public Sprite Sprite;
        public CardScript Script;
    }
}