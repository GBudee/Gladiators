using System.Collections.Generic;
using DG.Tweening;
using GInput;
using MEC;
using State;
using UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Display
{
    public class BoardDisplay : ZoneDisplay
    {
        [SerializeField] private HUDTarget _ZoneButton;
        [FormerlySerializedAs("_DisplayAnchors")] [SerializeField] private List<Transform> _PuckAnchors;
        [SerializeField] private ParticleSystem _SpawnArriveParticle;
        
        public HUDTarget ZoneButton => _ZoneButton;
        
        void Start()
        {
            foreach (var element in _PuckAnchors) element.gameObject.SetActive(false);
        }
        
        public void UpdateDisplay(GameState gameState, InputController input, Zone zone, PlayerIndex localSide)
        {
            bool allowTargeting = false;
            if (input.AllowInput && input.CurrentState != InputState.Default)
            {
                var globalSide = gameState.LocalPlayer == PlayerIndex.One ? localSide : localSide.Converse();
                if (input.ValidZoneTargets.Contains((globalSide, zone)))
                {
                    allowTargeting = true;
                }
            }
            
            _ZoneButton.interactable = allowTargeting;
        }
        
        public override IEnumerator<float> UpdateContents(bool instant)
        {
            // TODO: Put the card on the board
            SortZone();
            
            const float DURATION = .4f;
            int index = 0;
            foreach (var actor in _contents)
            {
                actor.gameObject.SetActive(true);
                actor.ShowCard(false);
                actor.ShowCost(false);
                actor.transform.SetParent(transform);
                actor.transform.SetSiblingIndex(index + 1); // Accounting for board targeting reticle
                var destPos = _PuckAnchors[index].position;
                if (instant)
                {
                    actor.transform.position = destPos;
                    actor.transform.localScale = Vector3.one * 1f;
                    actor.MovedThisFrame = false;
                }
                else
                {
                    //bool wasInHand = (Zone)actor.GetTag(Tag.PrevZone) == Zone.Hand;
                    if (actor.MovedThisFrame)
                    {
                        actor.transform.localScale = Vector3.one;
                        actor.gameObject.SetActive(false);
                        Instantiate(_SpawnArriveParticle, destPos, Quaternion.identity, transform);
                        DOTween.Sequence()
                            .AppendInterval(.3f)
                            .AppendCallback(() => actor.transform.position = destPos)
                            .AppendCallback(() => actor.gameObject.SetActive(true));
                        
                        actor.MovedThisFrame = false;
                    }
                    else
                    {
                        actor.transform.DOMove(destPos, DURATION).SetEase(Ease.OutQuart);
                        actor.transform.DOScale(1f, DURATION * .5f);
                    }
                }
                
                index++;
            }
            
            if (!instant) yield return Timing.WaitForSeconds(DURATION);
        }
    }
}