using System.Collections.Generic;

namespace State
{
    public class Entity
    {
        // State
        private Dictionary<Tag, int> _tags = new();
        
        // Packet registration
        private GameState.AddPacketAction _addPacket;
        
        // Constructors
        public Entity(int id, GameState.AddPacketAction addPacket = null)
        {
            _addPacket = addPacket;
            _tags[Tag.EntityID] = id; // No packet generated due to create packet
        }
        
        // Tag handling
        public int GetTag(Tag tag) => _tags.TryGetValue(tag, out var result) ? result : 0;
        public void SetTag(Tag tag, int value)
        {
            if (_addPacket == null || GetTag(tag) == value) return;
            _addPacket(new Packet.ChangeTag{ EntityID = ID, Tag = tag, NewValue = value });
            _tags[tag] = value;
        }
        
        // Helpers for main tags
        public int ID => _tags[Tag.EntityID];
        public PlayerIndex Controller
        {
            get => (PlayerIndex) GetTag(Tag.Controller);
            set => SetTag(Tag.Controller, (int)value);
        }
        public Zone Zone
        {
            get => (Zone) GetTag(Tag.Zone);
            set => SetTag(Tag.Zone, (int)value);
        }
        public PlayerIndex Side
        {
            get => (PlayerIndex) GetTag(Tag.Side);
            set => SetTag(Tag.Side, (int) value);
        }
        public int ZonePos
        {
            get => GetTag(Tag.ZonePos);
            set => SetTag(Tag.ZonePos, value);
        }
        
        public CardType CardType
        {
            get => (CardType) GetTag(Tag.CardType);
            set => SetTag(Tag.CardType, (int) value);
        }
        public int Cost
        {
            get => GetTag(Tag.Cost);
            set => SetTag(Tag.Cost, value);
        }
        public int Power
        {
            get => GetTag(Tag.Power);
            set => SetTag(Tag.Power, value);
        }
        public int Armor
        {
            get => GetTag(Tag.Armor);
            set => SetTag(Tag.Armor, value);
        }
        
        public bool Exhausted
        {
            get => GetTag(Tag.Exhausted) > GetTag(Tag.ExtraActions);
            set
            {
                if (value) SetTag(Tag.Exhausted, GetTag(Tag.Exhausted) + 1);
                else if (GetTag(Tag.Stunned) > 0) SetTag(Tag.Exhausted, 2);
                else SetTag(Tag.Exhausted, 0);
            }
        }

        public bool IsInPlay() => Zone is Zone.Backline or Zone.Frontline;
    }
}