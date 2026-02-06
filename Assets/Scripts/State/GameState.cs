using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using State.CardScripts;
using State.Packet;
using UnityEngine;
using Action = State.Packet.Action;
using Random = UnityEngine.Random;

namespace State
{
    public class GameState : MonoBehaviour
    {
        [SerializeField] private Netcode.NetworkController _Network;
        
        public delegate GameplayPacket AddPacketAction(GameplayPacket gameplayPacket, bool beginSubtree = false);
        
        // Packet tree state
        // The Queues are semaphores for packets that want to be interpreted by the display or network systems.
        // They are enqueued at Update() timing, and dequeued at LateUpdate() timing.
        public Queue<GameplayPacket> NetworkQueue { get; } = new();
        public Queue<GameplayPacket> DisplayQueue { get; } = new();
        public int PacketTreeIndex { get; private set; }
        
        private bool _createPackets = true;
        private GameplayPacket _packetTree = null;
        private GameplayPacket _activeParent = null;
        
        // Player state
        public PlayerIndex LocalPlayer { get; set; }
        public PlayerIndex ActivePlayer { get; private set; }
        
        // Entity state
        public IEnumerable<Entity> Entities => _entities;
        public IEnumerable<Entity> EntitiesInZone(Zone zone, PlayerIndex side) => _entities.Where(x => x.Zone == zone && x.Side == side);
        
        private List<Entity> _entities = new();
        private int lastEntityID = 0;
        
        void Awake()
        {
            Service.DefLookup.LoadAll();
            _Network.OnNetworkConnectionComplete += (isHost) =>
            {
                ActivePlayer = PlayerIndex.One;
                if (isHost)
                {
                    LocalPlayer = PlayerIndex.One;
                    InitGame();
                }
                else
                {
                    LocalPlayer = PlayerIndex.Two;
                }
            };
            
            _Network.RegisterForPacket(PacketType.Initialize, reader => AcceptRemotePacket(GameplayPacket.ReadPacket(reader, PacketType.Initialize)));
            _Network.RegisterForPacket(PacketType.Action, reader => AcceptRemotePacket(GameplayPacket.ReadPacket(reader, PacketType.Action)));
            _Network.RegisterForPacket(PacketType.EndTurn, reader => AcceptRemotePacket(GameplayPacket.ReadPacket(reader, PacketType.EndTurn)));
            _Network.RegisterForPacket(PacketType.GameOver, reader => AcceptRemotePacket(GameplayPacket.ReadPacket(reader, PacketType.GameOver)));
        }
        
        void LateUpdate()
        {
            while (NetworkQueue.Count > 0)
            {
                var nextPacket = NetworkQueue.Dequeue();
                _Network.SendPacket(nextPacket.PacketType, nextPacket);
            }
        }

        void InitGame()
        {
            // Init
            {
                var initPacket = AddPacket(new Initialize());
                
                // Populate starting board state
                for (int i = 0; i < 2; i++)
                {
                    var deckDef = Service.DefLookup.GetDeckDef(i + 1);
                    var player = (PlayerIndex) i;
                    foreach (var cardDefID in deckDef.Cards)
                    {
                        for (int j = 2; j > 0; j--) // Create 2 of each card
                        {
                            var newCard = CreateCard(cardDefID, player);
                            bool isHero = newCard.CardType is CardType.Hero;
                            if (newCard.CardType is CardType.Hero) newCard.SetTag(Tag.CannotMove, 1);
                            MoveToZone(newCard, isHero ? Zone.Frontline : Zone.Deck, player);
                            if (isHero) j--; // Only create one hero
                        }
                    }
                    
                    // Initialize mana
                    SetMaxMana(player, player == PlayerIndex.One ? 1 : 0);
                    SetMana(player, player == PlayerIndex.One ? 1 : 0);
                    
                    // Shuffle deck
                    ShuffleZone(Zone.Deck, player);
                }
                
                EnqueuePacketTree(initPacket);
            }
            
            // Draw
            for (int i = 0; i < 2; i++)
            {
                var player = (PlayerIndex) i;
                var actionPacket = AddPacket(new Action{ InstantWhenRemote = true });
                actionPacket.SourcePlayer = player; // For InstantWhenRemote
                DrawCards(3, player);
                int mulliganDraw = 0;
                foreach (var card in EntitiesInZone(Zone.Hand, player))
                {
                    if (card.Cost > 3)
                    {
                        MoveToZone(card, Zone.Deck, player);
                        mulliganDraw++;
                    }
                }
                ShuffleZone(Zone.Deck, player);
                DrawCards(mulliganDraw, player);
                
                EnqueuePacketTree(actionPacket);
            }
        }
        
        void AcceptRemotePacket(GameplayPacket packet)
        {
            void UpdateRecursively(GameplayPacket p)
            {
                if (p is EndTurn endTurn)
                {
                    ActivePlayer = endTurn.NextTurn;
                }
                
                if (p is CreateEntity createEntity)
                {
                    var defPacket = p.Children.FirstOrDefault(x => x is ChangeTag {Tag: Tag.CardDef}) as ChangeTag;
                    if (defPacket == null) Debug.LogError("DEF PACKET NULL");
                    var defID = defPacket?.NewValue ?? 0;
                    var card = CreateCard(defID, null);
                    Debug.Assert(card.ID == createEntity.EntityID);
                }
                
                if (p is ChangeTag changeTag)
                {
                    GetEntity(changeTag.EntityID).SetTag(changeTag.Tag, changeTag.NewValue);
                }
                
                foreach (var child in p.Children) UpdateRecursively(child);
            }
            
            // Apply packet changes to state (don't create new packets)
            _createPackets = false;
            UpdateRecursively(packet);
            _createPackets = true;
            
            // Push packet to display system
            DisplayQueue.Enqueue(packet);
            PacketTreeIndex++;
        }
        
        public Card CreateCard(int cardDefID, PlayerIndex? controller)
        {
            lastEntityID++;
            var createPacket = AddPacket(new CreateEntity{ EntityID = lastEntityID }, beginSubtree: true);
            var card = new Card(lastEntityID, cardDefID, AddPacket);
            if (controller.HasValue) card.Controller = controller.Value;
            _entities.Add(card);
            EndSubtree(createPacket);
            return card;
        }
        
        // Public actions
        public bool CanAct(int entityID)
        {
            var entity = GetEntity(entityID);
            bool isTurn = ActivePlayer == LocalPlayer && entity.Controller == LocalPlayer;
            if (!isTurn) return false;
            if (entity.Zone == Zone.Hand)
            {
                if (entity.Cost > GetMana(entity.Controller)) return false;
            }
            if (entity.IsInPlay())
            {
                if (entity.Exhausted) return false;
            }
            if (GetValidZoneTargets(entityID).Count > 0) return true;
            if (GetValidEntityTargets(entityID).Count > 0) return true;
            return false;
        }
        
        public HashSet<(PlayerIndex, Zone)> GetValidZoneTargets(int entityID)
        {
            var entity = GetEntity(entityID);
            var result = new HashSet<(PlayerIndex, Zone)>();
            if (entity.Exhausted || entity.GetTag(Tag.CannotMove) > 0) return result;
            if (entity.CardType == CardType.Spell)
            {
                if (GetAbility(entity, AbilityType.Main) is CardAbility_RowTarget entityTargetAbility)
                    foreach ((Zone zone, PlayerIndex playerIndex) in entityTargetAbility.GetRowTargets(this, entity))
                    {
                        result.Add((playerIndex, zone));
                    }
            }
            else
            {
                var side = entity.Side;
                if (entity.Zone == Zone.Hand && !ZoneFull(Zone.Backline, side, entity)) result.Add((side, Zone.Backline));
                else if (entity.Zone == Zone.Backline && !ZoneFull(Zone.Frontline, side, entity)) result.Add((entity.Controller, Zone.Frontline));
                else if (entity.Zone == Zone.Frontline && side == entity.Controller)
                {
                    if (!ZoneFull(Zone.Backline, side, entity)) result.Add((side, Zone.Backline));
                    if (!ZoneFull(Zone.Frontline, side.Converse(), entity)) result.Add((side.Converse(), Zone.Frontline));
                }
                else if (entity.Zone == Zone.Frontline && side != entity.Controller)
                {
                    if (!ZoneFull(Zone.Frontline, side.Converse(), entity)) result.Add((side.Converse(), Zone.Frontline));
                }
            }
            return result;
        }
        
        public HashSet<int> GetValidEntityTargets(int sourceID)
        {
            var source = GetEntity(sourceID);
            var result = new HashSet<int>();
            if (source.Exhausted) return result;
            if (source.CardType == CardType.Spell)
            {
                if (GetAbility(source, AbilityType.Main) is CardAbility_EntityTarget entityTargetAbility)
                    foreach (var element in entityTargetAbility.GetEntityTargets(this, source))
                    {
                        result.Add(element);
                    }
            }
            else
            {
                if (source.Zone == Zone.Hand) return result;
                if (GetAbility(source, AbilityType.Main) is CardAbility_EntityTarget entityTargetAbility)
                    foreach (var element in entityTargetAbility.GetEntityTargets(this, source))
                    {
                        result.Add(element);
                    }
                if (source.Power == 0) return result;
                var reach = source.GetTag(Tag.Reach) > 0;
                foreach (var row in RowsInRange(source.Zone, source.Side, source.Controller, reach ? 2 : 1))
                {
                    bool tauntInRange = false;
                    foreach (var enemy in EntitiesInZone(row.zone, row.side).Where(x => x.Controller != source.Controller))
                    {
                        if (enemy.GetTag(Tag.Taunt) > 0)
                        {
                            if (!tauntInRange) result.Clear();
                            result.Add(enemy.ID);
                            tauntInRange = true;
                        }
                        else
                        {
                            if (!tauntInRange) result.Add(enemy.ID);
                        }
                    }
                }
            }
            
            return result;
        }
        
        public void ZoneTargetedAction(int sourceEntityID, Zone zone, PlayerIndex side)
        {
            var actionPacket = AddPacket(new Action());
            var source = GetEntity(sourceEntityID);
            
            if (source.Zone == Zone.Hand) SetMana(source.Controller, GetMana(source.Controller) - source.Cost);
            else source.Exhausted = true;
            if (source.CardType == CardType.Spell)
            {
                if (GetAbility(source, AbilityType.Main) is CardAbility_RowTarget rowTargetAbility)
                    if (rowTargetAbility.GetRowTargets(this, source).Any(x => x == (zone, side)))
                    {
                        rowTargetAbility.Activate_RowTarget(this, source, side, zone);
                    }
                MoveToZone(source, Zone.Graveyard, source.Controller);
            }
            else
            {
                var fromHand = source.Zone == Zone.Hand;
                MoveToZone(source, zone, side);
                if (fromHand && GetAbility(source, AbilityType.Battlecry) is CardAbility_NoTarget noTargetAbility)
                    noTargetAbility.Activate(this, source);
            }
            EnqueuePacketTree(actionPacket);
        }
        
        public void EntityTargetedAction(int sourceEntityID, int targetEntityID)
        {
            var actionPacket = AddPacket(new Action());
            var source = GetEntity(sourceEntityID);
            var target = GetEntity(targetEntityID);
            if (source.Zone == Zone.Hand) SetMana(source.Controller, GetMana(source.Controller) - source.Cost);
            if (source.CardType == CardType.Spell)
            {
                if (GetAbility(source, AbilityType.Main) is CardAbility_EntityTarget entityTargetAbility)
                    if (entityTargetAbility.GetEntityTargets(this, source).Any(x => x == targetEntityID))
                    {
                        entityTargetAbility.Activate_EntityTarget(this, source, target);
                    }
                MoveToZone(source, Zone.Graveyard, source.Controller);
            }
            else if (source.IsInPlay())
            {
                source.Exhausted = true;
                bool activatedAbility = false;
                if (GetAbility(source, AbilityType.Main) is CardAbility_EntityTarget entityTargetAbility)
                    if (entityTargetAbility.GetEntityTargets(this, source).Any(x => x == targetEntityID))
                    {
                        entityTargetAbility.Activate_EntityTarget(this, source, target);
                        activatedAbility = true;
                    }
                if (!activatedAbility) Attack(source, target);
            }
            EnqueuePacketTree(actionPacket);
        }
        
        public void EndTurn()
        {
            if (ActivePlayer == LocalPlayer)
            {
                ActivePlayer = ActivePlayer.Converse();
                var endTurnPacket = AddPacket(new EndTurn{ NextTurn = ActivePlayer });
                foreach (var entity in _entities.Where(x => x.Controller != ActivePlayer))
                {
                    entity.SetTag(Tag.Stunned, 0);
                    if (entity.GetTag(Tag.DieAtTurnEnd) > 0) EvalDeath(entity, forced: true);
                }
                foreach (var entity in _entities.Where(x => x.Controller == ActivePlayer))
                {
                    entity.Exhausted = false;
                    if (entity.GetTag(Tag.ReachExpires) > 0)
                    {
                        entity.SetTag(Tag.Reach, 0);
                        entity.SetTag(Tag.ReachExpires, 0);
                    }
                }
                DrawCards(1, ActivePlayer);
                SetMaxMana(ActivePlayer, Mathf.Min(GetMaxMana(ActivePlayer) + 1, 10));
                SetMana(ActivePlayer, GetMaxMana(ActivePlayer));
                EnqueuePacketTree(endTurnPacket);
            }
        }
        
        // Helpers
        public Entity GetEntity(int entityID) => _entities[entityID - 1];
        public int GetMana(PlayerIndex player) => GetHero(player).GetTag(Tag.Mana);
        public int GetMaxMana(PlayerIndex player) => GetHero(player).GetTag(Tag.MaxMana);
        public void SetMana(PlayerIndex player, int value) => GetHero(player).SetTag(Tag.Mana, value);
        public void SetMaxMana(PlayerIndex player, int value) => GetHero(player).SetTag(Tag.MaxMana, value);
        public Entity GetHero(PlayerIndex player) => _entities.First(x => x.CardType is CardType.Hero && x.Controller == player);
        
        // Packet handling
        public GameplayPacket AddPacket(GameplayPacket packet, bool beginSubtree = false)
        {
            if (!_createPackets) return packet;
            
            if (_packetTree == null)
            {
                _packetTree = packet;
                _activeParent = packet;
                packet.SourcePlayer = LocalPlayer;
            }
            else
            {
                _activeParent.Children.Add(packet);
                packet.Parent = _activeParent;
                packet.SourcePlayer = packet.Parent.SourcePlayer;
                if (beginSubtree) _activeParent = packet;
            }
            
            return packet;
        }
        
        private void EndSubtree(GameplayPacket packet)
        {
            if (!_createPackets) return;
            Debug.Assert(_activeParent == packet, "Subtree close using invalid packet");
            _activeParent = packet.Parent;
        }
        
        private void EnqueuePacketTree(GameplayPacket packet)
        {
            Debug.Assert(_packetTree == packet, "Tree close using invalid packet");
            if (packet != null)
            {
                NetworkQueue.Enqueue(packet);
                DisplayQueue.Enqueue(packet);
                PacketTreeIndex++;
            }
            _packetTree = null;
            _activeParent = null;
        }
        
        // Entity abilities
        public void DrawCards(int count, PlayerIndex player, int? forceCardDefID = null)
        {
            for (int i = 0; i < count; i++)
            {
                var topOfDeck = EntitiesInZone(Zone.Deck, player).OrderByDescending(x => x.ZonePos).FirstOrDefault();
                if (forceCardDefID != null) topOfDeck = EntitiesInZone(Zone.Deck, player).FirstOrDefault(x => x.GetTag(Tag.CardDef) == forceCardDefID) ?? topOfDeck;
                if (topOfDeck != null && EntitiesInZone(Zone.Hand, player).Count() < 8)
                {
                    MoveToZone(topOfDeck, Zone.Hand, player);
                }
                else break;
            }
        }
        
        public Entity Summon(Entity source, int cardDefID, Zone zone, PlayerIndex side)
        {
            if (zone != Zone.Backline && zone != Zone.Frontline || ZoneFull(zone, side, source)) return null;
            var newCard = CreateCard(cardDefID, source.Controller);
            MoveToZone(newCard, zone, side);
            return newCard;
        }
        
        private void Attack(Entity source, Entity target)
        {
            var attackPacket = AddPacket(new Attack{ SourceEntityID = source.ID, TargetEntityID = target.ID }, beginSubtree: true);
            var sourcePower = source.Power;
            var targetPower = target.Power;
            if (source.GetTag(Tag.ImmuneWhileAttacking) == 0) DealDamage(source, targetPower);
            DealDamage(target, sourcePower);
            EvalDeath(source);
            EvalDeath(target);
            
            EndSubtree(attackPacket);
        }
        
        // Zone manipulation
        private void MoveToZone(Entity entity, Zone zone, PlayerIndex side, int zonePos = 0)
        {
            var movePacket = AddPacket(new Move(), beginSubtree: true);
            var prevSide = entity.Side;
            var prevZone = entity.Zone;
            entity.SetTag(Tag.PrevZone, (int)prevZone);
            entity.ZonePos = 0;
            entity.Side = side;
            entity.Zone = zone;
            entity.ZonePos = zonePos;
            NormalizeZone(prevZone, prevSide);
            NormalizeZone(zone, side);
            if (prevZone is Zone.Backline or Zone.Frontline)
                if (GetAbility(entity, AbilityType.Trigger_OnMove) is CardAbility_NoTarget triggerAbility)
                {
                    triggerAbility.Activate(this, entity);
                }
            
            EndSubtree(movePacket);
        }
        
        private void NormalizeZone(Zone zone, PlayerIndex side)
        {
            if (zone == Zone.Invalid) return;
            var zerosGoLast = Comparer<int>.Create((lhs, rhs) => lhs == 0 || rhs == 0 ? rhs - lhs : lhs - rhs);
            int i = 1;
            foreach (var entity in EntitiesInZone(zone, side).OrderBy(x => x.ZonePos, zerosGoLast))
            {
                entity.ZonePos = i;
                i++;
            }
        }
        
        private void ShuffleZone(Zone zone, PlayerIndex side)
        {
            if (zone == Zone.Invalid) return;
            var randomizer = Comparer<float>.Create((lhs, rhs) => Random.Range(Int32.MinValue, Int32.MaxValue));
            int i = 1;
            foreach (var entity in EntitiesInZone(zone, side).OrderBy(x => x.ZonePos, randomizer))
            {
                entity.ZonePos = i;
                i++;
            }
        }

        public bool ZoneFull(Zone zone, PlayerIndex side, Entity source = null)
        {
            var zoneLimit = zone switch { Zone.Backline => 4, Zone.Frontline => 5, _ => 0 };
            if (source == null || EntitiesInZone(zone, side).Any(x => x.Controller != source.Controller && x.GetTag(Tag.Taunt) > 0)) return true;
            return EntitiesInZone(zone, side).Count() > zoneLimit;
        }
        
        private List<(Zone zone, PlayerIndex side)> RowsInRange(Zone zone, PlayerIndex side, PlayerIndex controller, int range)
        {
            var result = new List<(Zone, PlayerIndex)>();
            if (zone != Zone.Backline && zone != Zone.Frontline) return result;
            
            var beginCount = false;
            foreach (var row in RowOrderForPlayer(controller))
            {
                result.Add(row);
                if (row == (zone, side)) beginCount = true;
                if (beginCount) range -= 1;
                if (range < 0 && beginCount) return result;
            }
            return result;
        }
        
        public IEnumerable<(Zone zone, PlayerIndex side)> RowOrderForPlayer(PlayerIndex player)
        {
            yield return (Zone.Backline, player);
            yield return (Zone.Frontline, player);
            yield return (Zone.Frontline, player.Converse());
            yield return (Zone.Backline, player.Converse());
        }
        
        public void DealDamage(Entity entity, int damage)
        {
            if (entity.GetTag(Tag.Barrier) > 0)
            {
                entity.SetTag(Tag.Barrier, 0);
                return;
            }
            var armorDmg = Mathf.Min(entity.Armor, damage);
            entity.Armor -= armorDmg;
            var powerDmg = Mathf.Min(entity.Power, damage);
            entity.Power -= powerDmg;
        }
        
        public void EvalDeath(Entity entity, bool forced = false)
        {
            if (!forced && (entity.Power > 0 || entity.Armor > 0)) return;
            
            var prev = (entity.Zone, entity.Side);
            entity.Zone = Zone.Graveyard;
            entity.Side = entity.Controller;
            NormalizeZone(prev.Zone, prev.Side);
            
            if (entity.CardType == CardType.Hero)
            {
                AddPacket(new GameOver { Winner = entity.Controller.Converse() });
            }
            else if (GetAbility(entity, AbilityType.Deathrattle) is CardAbility_RowTarget triggerAbility)
            {
                triggerAbility.Activate_RowTarget(this, entity, prev.Side, prev.Zone);
            }
        }
        
        private CardAbility GetAbility(Entity entity, AbilityType abilityType) => (entity as Card).Abilities.FirstOrDefault(x => x.AbilityType == abilityType);
    }
}
