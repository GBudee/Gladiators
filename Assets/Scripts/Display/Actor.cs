using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using GInput;
using MEC;
using State;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Display
{
    public class Actor : MonoBehaviour
    {
        [Serializable]
        public struct TagIcon
        {
            public Tag Tag;
            public GameObject Icon;
        }
        
        [Header("Display")]
        [SerializeField] private Text _Cost;
        [SerializeField] private Transform _CostAnchor;
        [SerializeField] private Text _Power;
        [SerializeField] private Image _PowerBackground;
        [SerializeField] private PerPlayerCollection<Sprite> _PowerSprites;
        [SerializeField] private PerPlayerCollection<Color> _PowerSpriteColors;
        [SerializeField] private PerPlayerCollection<Color> _PowerTextColors;
        [SerializeField] private Text _Armor;
        [SerializeField] private Text _Name;
        [SerializeField] private Transform _Puck;
        [SerializeField] private Transform _Card;
        [SerializeField] private Image _Tint;
        [SerializeField] private Color _LocalTint;
        [SerializeField] private Color _RemoteTint;
        [SerializeField] private Image _Illustration;
        [SerializeField] private Text _IllustrationBackup;
        [SerializeField] private ArrowEffect _Arrow;
        [SerializeField] private List<TagIcon> _TagIcons;
        [SerializeField] private ParticleSystem prefab_AttackPS;
        [SerializeField] private ParticleSystem prefab_ImpactPS;
        [SerializeField] private ParticleSystem prefab_BuffPS;
        [SerializeField] private ParticleSystem prefab_ImpactPS_Small;
        [SerializeField] private bool DEBUG_ActorState;
        
        [Header("Input")] 
        [SerializeField] private HUDTarget _CardButton;
        [SerializeField] private HUDTarget _PuckButton;
        
        public int EntityID => _tags[Tag.EntityID];
        public HUDTarget CardButton => _CardButton;
        public HUDTarget PuckButton => _PuckButton;
        public bool MovedThisFrame { get; set; }
        
        private Dictionary<Tag, int> _tags = new();
        private System.Func<(PlayerIndex, Zone), ZoneDisplay> _getZone;
        private bool _draggingPuck;
        private (bool canAct, int lastIndex) _canActCache;

        public void Initialize(int entityID, System.Func<(PlayerIndex, Zone), ZoneDisplay> getZone)
        {
            gameObject.name = $"Entity {entityID.ToString()}";
            _getZone = getZone;
            _tags[Tag.EntityID] = entityID;
            
            _Armor.transform.parent.gameObject.SetActive(false);
            _Power.transform.parent.gameObject.SetActive(false);
            _Cost.transform.parent.gameObject.SetActive(false);
            _CardButton.interactable = _PuckButton.interactable = true;
        }
        
        public void AdoptPuckPosition() // TODO: Make this a semaphore in Input instead of an explicit call
        {
            transform.position = _Puck.position;
            _Puck.localPosition = Vector3.zero;
            ShowCard(false);
        }
        
        public void UpdateDisplay(GameState gameState, InputController input, bool blockedByAnim) // Runs after packets in lateUpdate
        {   
            if (DEBUG_ActorState)
            {
                Debug.Log($"Controller: {gameState.GetEntity(EntityID).Controller}, LocalPlayer: {gameState.LocalPlayer}, CurrentTurn: {gameState.ActivePlayer}");
            }
            
            // Power bauble
            var isLocal = gameState.LocalPlayer == Controller ? PlayerIndex.One : PlayerIndex.Two;
            _Power.color = _PowerTextColors[isLocal];
            _PowerBackground.sprite = _PowerSprites[isLocal];
            _PowerBackground.color = _PowerSpriteColors[isLocal];
            _Tint.color = isLocal == PlayerIndex.One ? _LocalTint : _RemoteTint;
            
            // Input state display
            bool allowInput = input.AllowInput && !blockedByAnim;
            bool returnPuck = true;
            bool actionAvailable = false;
            bool enemyTarget = false;
            bool alliedTarget = false;
            bool showArrow = false;
            if (allowInput)
            {
                if (input.CurrentState == InputState.Default)
                {
                    // TODO: Cache this on InputController after changes to server state
                    if (_canActCache.lastIndex < gameState.PacketTreeIndex)
                    {
                        _canActCache = (gameState.CanAct(EntityID), gameState.PacketTreeIndex);
                    }
                    if (_canActCache.canAct) actionAvailable = true;
                }
                else if (input.ValidEntityTargets.Contains(EntityID))
                {
                    enemyTarget = input.ControlledActor.GetTag(Tag.Controller) != GetTag(Tag.Controller);
                    alliedTarget = !enemyTarget;
                }
                
                if (input.CurrentState == InputState.MovingAlly)
                {
                    if (input.ControlledActor == this)
                    {
                        // Dragging for moves
                        _Puck.localPosition = input.TargetPos.Value - input.InitialDragPos.Value;
                        returnPuck = false;
                        actionAvailable = true;
                    }
                }
                if (input.CurrentState is InputState.TargetingAlly or InputState.TargetingHero or InputState.TargetingSpell)
                {
                    if (input.ControlledActor == this)
                    {
                        var arrowPos = input.HoveredActor != null ? input.HoveredActor.transform.position : (Vector3)input.TargetPos.Value;
                        _Arrow.Show(_Puck.position, arrowPos);
                        showArrow = true;
                        actionAvailable = true;
                    }
                }
            }
            
            _CardButton.Hide(!actionAvailable && !enemyTarget && !alliedTarget);
            _PuckButton.Hide(!actionAvailable && !enemyTarget && !alliedTarget);
            _PuckButton.TargetMode(enemyTarget || alliedTarget);
            _PuckButton.ForceSelected(alliedTarget);
            const float SPEED = 20f;
            if (returnPuck) _Puck.localPosition = Vector3.Lerp(_Puck.localPosition, Vector3.zero, Mathf.Min(1f, SPEED * Time.deltaTime));
            if (!showArrow) _Arrow.Hide();
            _Cost.transform.parent.position = _CostAnchor.transform.position;
        }
        
        public void ShowCard(bool value)
        {
            _Card.gameObject.SetActive(value);
            _CardButton.gameObject.SetActive(value);
            _PuckButton.gameObject.SetActive(!value);
        }
        
        public void ShowCost(bool value)
        {
            _Cost.transform.parent.gameObject.SetActive(value);
        }

        public IEnumerator<float> AttackAnim(Actor targetActor)
        {
            const float ACTOR_RADIUS = 15;
            var travelTarget = transform.InverseTransformPoint(targetActor.transform.position);
            travelTarget = travelTarget.normalized * (travelTarget.magnitude - ACTOR_RADIUS);
            
            const float DURATION = .4f;
            transform.DOPunchPosition(travelTarget, DURATION, 3, .75f);
            yield return Timing.WaitForSeconds(DURATION * .5f);
            targetActor.AttackImpact();
            yield return Timing.WaitForSeconds(DURATION * .5f);
        }
        
        public IEnumerator<float> SpellAnim(Actor targetActor, bool buff)
        {
            var travelTarget = targetActor.transform.position;
            
            const float DURATION = .5f;
            var projectile = Instantiate(buff ? prefab_BuffPS : prefab_ImpactPS, transform.position, Quaternion.identity, transform.parent);
            DOTween.Sequence()
                .Append(projectile.transform.DOMove(travelTarget, .3f))
                .AppendInterval(.3f);
            yield return Timing.WaitForSeconds(DURATION);
        }
        
        public void AttackImpact()
        {
            Instantiate(prefab_AttackPS, transform.position, Quaternion.identity, transform);
        }
        
        public int GetTag(Tag tag) => _tags.TryGetValue(tag, out var result) ? result : 0;
        
        public void SetTag(Tag tag, int value)
        {
            if (tag == Tag.CardDef)
            {
                var cardDef = Service.DefLookup.GetCardDef(value);
                _Illustration.gameObject.SetActive(cardDef.Sprite != null);
                _IllustrationBackup.transform.parent.gameObject.SetActive(cardDef.Sprite == null);
                if (cardDef.Sprite != null) _Illustration.sprite = cardDef.Sprite;
                else _IllustrationBackup.text = cardDef.Name;
                
                _Name.text = cardDef.Name;
            }
            else if (tag == Tag.Cost)
            {
                _Cost.transform.parent.gameObject.SetActive(value != 0);
                _Cost.text = value.ToString();
            }
            else if (tag == Tag.Power)
            {
                _Power.transform.parent.gameObject.SetActive(value != 0);
                _Power.text = value.ToString();
                if (value < GetTag(tag))
                {
                    Instantiate(prefab_ImpactPS_Small, _Power.transform.position, Quaternion.identity, _Power.transform.parent);
                }
            }
            else if (tag == Tag.Armor)
            {
                _Armor.transform.parent.gameObject.SetActive(value != 0);
                _Armor.text = value.ToString();
                if (value < GetTag(tag))
                {
                    Instantiate(prefab_ImpactPS_Small, _Armor.transform.position, Quaternion.identity, _Armor.transform.parent);
                }
            }
            else if (tag == Tag.Zone || tag == Tag.Side)
            {
                var priorZoneDisplay = _getZone((Side, Zone));
                if (priorZoneDisplay != null) priorZoneDisplay.RemoveActor(this);
                _tags[tag] = value; // Ech, it's doubled but it doesn't matter
                var newZone = _getZone((Side, Zone));
                if (newZone != null)
                {
                    newZone.AddActor(this);
                    MovedThisFrame = true;
                }
            }
            
            var tagIcon = _TagIcons.FirstOrDefault(x => x.Tag == tag).Icon;
            if (tagIcon != null) tagIcon.SetActive(value > 0);
            
            _tags[tag] = value;
        }
        
        public PlayerIndex Controller => (PlayerIndex) GetTag(Tag.Controller);
        public Zone Zone => (Zone) GetTag(Tag.Zone);
        public PlayerIndex Side => (PlayerIndex) GetTag(Tag.Side);
        public int ZonePos => GetTag(Tag.ZonePos);
    }
}