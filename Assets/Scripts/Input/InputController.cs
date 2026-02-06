using System.Collections.Generic;
using System.Linq;
using State;
using State.Packet;
using UI;
using UnityEngine;
using Utilities;

namespace GInput
{
    public enum InputState { Default, MovingAlly, TargetingAlly, TargetingHero, TargetingSpell }
    public class InputController : MonoBehaviour
    {
        // TODO: Input state enum
        // TODO: Register actors' HudButtons
        // THEN: Actors in lateupdate show highlight state based on availability
        // THEN: Look up the entity from gamestate on click
        [SerializeField] private GameState _GameState;
        [SerializeField] private Canvas _GameplayCanvas;

        public bool AllowInput { get; private set; } = true;
        
        public InputState CurrentState { get; set; }
        public Display.Actor ControlledActor { get; private set; }
        public HashSet<(PlayerIndex, Zone)> ValidZoneTargets { get; private set; } = new();
        public HashSet<int> ValidEntityTargets { get; private set; } = new();
        public Display.Actor HoveredActor { get; private set; }
        public Vector2? TargetPos { get; private set; }
        public Vector2? InitialDragPos { get; private set; } // TODO: Use spring ease to catch up to target pos w/ element?
        
        public Display.Actor ShowingBigCard { get; private set; }
        
        private Display.Actor _clickedActor;
        private double? _clickTime;
        
        void Update()
        {
            AllowInput = _GameState.ActivePlayer == _GameState.LocalPlayer;
            /*if (!AllowInput)
            {
                ClearState();
                return;
            }*/
            
            if (CurrentState != InputState.Default)
            {
                TargetPos = GetMousePos();
            }
        }
        
        public void RegisterActor(int entityID, Display.Actor actor)
        {
            System.Action dragBegin = () =>
            {
                _clickedActor = actor;
                _clickTime = Time.timeAsDouble;
                
                if (!AllowInput || !_GameState.CanAct(entityID)) return;
                
                ControlledActor = actor;
                InitialDragPos = GetMousePos();
                var isSpell = _GameState.GetEntity(entityID).CardType == CardType.Spell;
                var isHero = _GameState.GetEntity(entityID).CardType == CardType.Hero;
                CurrentState = isSpell ? InputState.TargetingSpell : (isHero ? InputState.TargetingHero : InputState.MovingAlly);
                ValidZoneTargets = _GameState.GetValidZoneTargets(entityID);
                ValidEntityTargets = _GameState.GetValidEntityTargets(entityID);
            };
            actor.CardButton.SetDragBeginAction(dragBegin);
            actor.PuckButton.SetDragBeginAction(dragBegin);
            
            System.Action dragTarget = () =>
            {
                if (CurrentState == InputState.Default) return;
                var selfTarget = ControlledActor == actor;
                if (!selfTarget && ValidEntityTargets.Contains(entityID))
                {
                    if (CurrentState == InputState.MovingAlly) CurrentState = InputState.TargetingAlly;
                    HoveredActor = actor;
                }
                else
                {
                    if (CurrentState == InputState.TargetingAlly) CurrentState = InputState.MovingAlly;
                    HoveredActor = null;
                }
            };
            actor.CardButton.SetDragTargetAction(dragTarget);
            actor.PuckButton.SetDragTargetAction(dragTarget);
            
            // TODO: Register onPointerUp w/ actor targets
            System.Action dragRelease = () =>
            {
                // Show bigCard if fast click
                const double CLICK_TIME = .4;
                if (_clickedActor == actor && Time.timeAsDouble - _clickTime < CLICK_TIME)
                {
                    ShowingBigCard = actor;
                    ClearState();
                    return;
                }
                
                // Clear state if no valid action targeted
                var selfTarget = ControlledActor == actor;
                if (!AllowInput || CurrentState == InputState.Default || !ValidEntityTargets.Contains(entityID) || ControlledActor == null)
                {
                    ClearState();
                    return;
                }
                
                // Execute entity targeted action
                _GameState.EntityTargetedAction(ControlledActor.EntityID, entityID);
                //ControlledActor.AdoptPuckPosition();
                ClearState();
            };
            actor.CardButton.SetDragReleaseAction(dragRelease);
            actor.PuckButton.SetDragReleaseAction(dragRelease);
        }
        
        public void RegisterZone(Zone zone, PlayerIndex localSide, Display.BoardDisplay boardDisplay)
        {
            System.Action dragTarget = () =>
            {
                if (CurrentState is InputState.TargetingAlly) CurrentState = InputState.MovingAlly;
                HoveredActor = null;
            };
            boardDisplay.ZoneButton.SetDragTargetAction(dragTarget);
            
            var globalSide = _GameState.LocalPlayer == PlayerIndex.One ? localSide : localSide.Converse();
            System.Action dragRelease = () =>
            {
                if (!AllowInput || !ValidZoneTargets.Contains((globalSide, zone)) || ControlledActor == null)
                {
                    ClearState();
                    return;
                }
                _GameState.ZoneTargetedAction(ControlledActor.EntityID, zone, globalSide);
                ControlledActor.AdoptPuckPosition();
                ClearState();
            };
            boardDisplay.ZoneButton.SetDragReleaseAction(dragRelease);
        }
        
        public void RegisterBigCardScrim(HUDButton scrimButton)
        {
            scrimButton.SetListener(() => ShowingBigCard = null);
        }

        public void RegisterEndTurn(HUDButton button)
        {
            button.SetListener(() =>
            {
                if (!AllowInput || CurrentState != InputState.Default) return;
                _GameState.EndTurn();
            });
        }
        
        private void ClearState()
        {
            CurrentState = InputState.Default;
            ControlledActor = null;
            _clickedActor = null;
            HoveredActor = null;
            TargetPos = null;
            InitialDragPos = null;
            _clickTime = null;
            ValidZoneTargets.Clear();
            ValidEntityTargets.Clear();
        }

        private Vector2 GetMousePos()
        {
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    _GameplayCanvas.transform as RectTransform,
                    Input.mousePosition,
                    Camera.main,
                    out var result)) return result;
            return Input.mousePosition / _GameplayCanvas.scaleFactor;
        }
    }
}