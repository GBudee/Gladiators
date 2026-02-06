using System;
using System.Collections.Generic;
using System.Linq;
using GInput;
using MEC;
using State;
using State.Packet;
using UnityEngine;

namespace Display
{
    public class DisplayController : MonoBehaviour
    {
        [Header("External")]
        [SerializeField] private GameState _GameState;
        [SerializeField] private InputController _Input;
        
        [Header("Displays")]
        [SerializeField] private GraveyardDisplay _GraveyardDisplay;
        [SerializeField] private PerPlayerCollection<HandDisplay> _HandDisplays;
        [SerializeField] private PerPlayerCollection<DeckDisplay> _DeckDisplays;
        [SerializeField] private PerPlayerCollection<BoardDisplay> _ArenaDisplays; // TODO: Switch to list of boardDisplays, w/ zone and localSide serialized to element
        [SerializeField] private PerPlayerCollection<BoardDisplay> _BaseDisplays;
        [SerializeField] private PerPlayerCollection<ManaDisplay> _ManaDisplays;
        [SerializeField] private GameOverDisplay _GameoverDisplay;
        
        [Header("Prefabs")]
        [SerializeField] private Actor prefab_Ally;
        [SerializeField] private Actor prefab_Spell;
        [SerializeField] private Actor prefab_Hero;
        
        private Dictionary<int, Actor> _actors = new();
        
        private Actor GetActor(int entityID) => _actors[entityID];
        
        public void Start()
        {
            _Input.RegisterZone(Zone.Backline, PlayerIndex.One, _BaseDisplays[PlayerIndex.One]);
            _Input.RegisterZone(Zone.Backline, PlayerIndex.Two, _BaseDisplays[PlayerIndex.Two]);
            _Input.RegisterZone(Zone.Frontline, PlayerIndex.One, _ArenaDisplays[PlayerIndex.One]);
            _Input.RegisterZone(Zone.Frontline, PlayerIndex.Two, _ArenaDisplays[PlayerIndex.Two]);
        }
        
        public void UpdateDisplay(bool blockedByAnim)
        {
            foreach (var actor in _actors.Values)
                if (actor.gameObject.activeSelf)
                {
                    actor.UpdateDisplay(_GameState, _Input, blockedByAnim);
                }
            
            _BaseDisplays[PlayerIndex.One].UpdateDisplay(_GameState, _Input, Zone.Backline, PlayerIndex.One);
            _BaseDisplays[PlayerIndex.Two].UpdateDisplay(_GameState, _Input, Zone.Backline, PlayerIndex.Two);
            _ArenaDisplays[PlayerIndex.One].UpdateDisplay(_GameState, _Input, Zone.Frontline, PlayerIndex.One);
            _ArenaDisplays[PlayerIndex.Two].UpdateDisplay(_GameState, _Input, Zone.Frontline, PlayerIndex.Two);
        }
        
        public void GameOver(PlayerIndex winner)
        {
            _GameoverDisplay.Show(youWon: winner == _GameState.LocalPlayer);
        }
        
        public void CreateCard(State.Packet.CreateEntity packet)
        {
            // TODO: Pick which element to spawn based on the packet's child CardType
            var cardType = packet.Children.OfType<ChangeTag>().FirstOrDefault(x => x.Tag == Tag.CardType);
            if (cardType == null)
            {
                Debug.Log($"No Card Type on entity: {packet.EntityID}");
                return;
            }
            var prefab = (CardType) cardType.NewValue switch
            {
                CardType.Hero => prefab_Hero,
                CardType.Spell => prefab_Spell,
                CardType.Ally => prefab_Ally,
                _ => null
            };
            
            var newActor = Instantiate(prefab, transform);
            newActor.Initialize(packet.EntityID,  x =>
            {
                (PlayerIndex globalSide, Zone zone) = x;
                var localSide = _GameState.LocalPlayer == PlayerIndex.One ? globalSide : globalSide.Converse();
                if (zone == Zone.Deck) return _DeckDisplays[localSide];
                if (zone == Zone.Hand) return _HandDisplays[localSide];
                if (zone == Zone.Backline) return _BaseDisplays[localSide];
                if (zone == Zone.Frontline) return _ArenaDisplays[localSide];
                if (zone == Zone.Graveyard) return _GraveyardDisplay;
                return null;
            });
            _Input.RegisterActor(packet.EntityID, newActor);
            _actors.Add(packet.EntityID, newActor);
        }
        
        public void ChangeTag(State.Packet.ChangeTag packet, bool instant = false)
        {
            if (packet.Tag == Tag.Mana) // Show mana updates
            {
                var globalSide = _GameState.GetEntity(packet.EntityID).Controller;
                var localSide = _GameState.LocalPlayer == globalSide ? PlayerIndex.One : PlayerIndex.Two;
                _ManaDisplays[localSide].SetValue(packet.NewValue);
            }
            
            GetActor(packet.EntityID).SetTag(packet.Tag, packet.NewValue);
        }

        public IEnumerator<float> AttackAnim(Attack attack)
        {
            var sourceActor = GetActor(attack.SourceEntityID);
            var targetActor = GetActor(attack.TargetEntityID);
            
            // TODO: Get source to target vec, then animate a punch along that vector
            yield return Timing.WaitUntilDone(sourceActor.AttackAnim(targetActor));
        }
        
        public IEnumerator<float> SpellAnim(Anim anim)
        {
            if (anim.EntityTarget != null)
            {
                var sourceActor = GetActor(anim.Source);
                var targetActor = GetActor(anim.EntityTarget.Value);
                yield return Timing.WaitUntilDone(sourceActor.SpellAnim(targetActor, anim.Buff));
            }
        }
        
        public IEnumerator<float> UpdateZones(bool instant)
        {
            List<CoroutineHandle> zoneUpdates = new();
            AddZonePair(_DeckDisplays);
            AddZonePair(_HandDisplays);
            AddZonePair(_BaseDisplays);
            AddZonePair(_ArenaDisplays);
            void AddZonePair<T>(PerPlayerCollection<T> zones) where T : ZoneDisplay
            {
                zoneUpdates.Add(Timing.RunCoroutine(zones[PlayerIndex.One].UpdateContents(instant)));
                zoneUpdates.Add(Timing.RunCoroutine(zones[PlayerIndex.Two].UpdateContents(instant)));
            }
            zoneUpdates.Add(Timing.RunCoroutine(_GraveyardDisplay.UpdateContents(instant)));
            if (!instant) yield return Timing.WaitUntilTrue(() => !zoneUpdates.Any(x => x.IsRunning));
        }
    }
}