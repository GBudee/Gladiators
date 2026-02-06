using System;
using System.Collections.Generic;
using System.Linq;
using MPUIKIT;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI
{
    public class HUDTarget : Selectable
    {
        [System.Serializable]
        public struct StateVisuals
        {
            public Sprite Sprite;
            public Color Color;
            public IHUDSelectable.State State;
        }
        
        [Header("HUD Button")] 
        [SerializeField] private bool _MaskRaycasts;
        [FormerlySerializedAs("_Foreground")] [SerializeField] private Image _Image;
        [FormerlySerializedAs("_ForegroundSprites")] [SerializeField] private List<StateVisuals> _DefaultSprites;
        [FormerlySerializedAs("_BackgroundSprites")] [SerializeField] private List<StateVisuals> _TargetSprites;
        [SerializeField] private Text _Text;
        
        public event System.Action<IHUDSelectable.State> OnStateTransition;
        public IHUDSelectable.State CurrentState { get; private set; }
        
        private System.Action _onDragBegin;
        private System.Action _onDragTarget;
        private System.Action _onDragRelease;
        private bool _hidden;
        private bool _forceHovered;
        private bool _forceSelected;
        private bool _targetMode;
        
        // Hover interaction
        private bool _mouseDown;
        private HUDTarget _target;

        protected override void Awake()
        {
            if (_MaskRaycasts) image.alphaHitTestMinimumThreshold = .5f;
            base.Awake();
        }

        public void Hide(bool value)
        {
            _hidden = value;
            DoStateTransition(currentSelectionState, false);
        }
        
        public void ForceHovered(bool value)
        {
            _forceHovered = value;
            DoStateTransition(currentSelectionState, false);
        }

        public void ForceSelected(bool value)
        {
            _forceSelected = value;
            DoStateTransition(currentSelectionState, false);
        }
        
        public void TargetMode(bool value)
        {
            _targetMode = value;
            DoStateTransition(currentSelectionState, false);
        }
        
        public void SetText(string value) => _Text.text = value;
        
        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            CurrentState = (IHUDSelectable.State) state;
            OnStateTransition?.Invoke(CurrentState);
            
            // Override state visuals
            if (state == SelectionState.Highlighted) state = SelectionState.Normal;
            var displayState = _forceHovered && state == SelectionState.Normal ? SelectionState.Highlighted : state;
            if (_forceSelected && displayState == SelectionState.Normal) displayState = SelectionState.Selected;
            if (_hidden) displayState = SelectionState.Disabled;
            
            // *** CUSTOM VISUALS ***
            if (_Image != null)
            {
                void UpdateStateVisuals(Image target, List<StateVisuals> visuals)
                {
                    var intendedVisual = visuals.FirstOrDefault(x => x.State == (IHUDSelectable.State)displayState);
                    if (intendedVisual.Sprite == null) intendedVisual = visuals[0];
                    target.sprite = intendedVisual.Sprite;
                    target.color = intendedVisual.Color;
                }
                if (_targetMode && _TargetSprites.Count > 0) UpdateStateVisuals(_Image, _TargetSprites);
                else if (_DefaultSprites.Count > 0) UpdateStateVisuals(_Image, _DefaultSprites);
            }
                        
            base.DoStateTransition(state, instant);
        }
        
        public void SetDragBeginAction(System.Action action) => _onDragBegin = action;

        public void SetDragTargetAction(System.Action action) => _onDragTarget = action;
        
        public void SetDragReleaseAction(System.Action action) => _onDragRelease = action;
        
        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            //Debug.Log($"Down {gameObject.transform.parent.parent.name}");
            _onDragBegin?.Invoke();
            _mouseDown = true;
        }

        void Update()
        {
            var mouseoverTarget = _mouseDown ? GetMouseoverTarget(Input.mousePosition) : null;
            if (mouseoverTarget != _target)
            {
                if (_target != null) _target.ForceHovered(false);
                if (mouseoverTarget != null) mouseoverTarget.ForceHovered(true);
                _target = mouseoverTarget;
                
                if (mouseoverTarget == null) _onDragTarget?.Invoke();
                else mouseoverTarget._onDragTarget?.Invoke();
            }
        }
        
        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            var mouseoverTarget = GetMouseoverTarget(eventData.position);
            if (mouseoverTarget == null) _onDragRelease?.Invoke();
            else mouseoverTarget._onDragRelease?.Invoke();
            _mouseDown = false;
        }
        
        private HUDTarget GetMouseoverTarget(Vector2 position)
        {
            // Resimulate raycast so we can invoke drag release on our target (if there is one)
            var pointer = new PointerEventData(EventSystem.current) { position = position };
            var raycastResults = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, raycastResults);
            foreach (RaycastResult result in raycastResults) {
                var hudTarget = result.gameObject.GetComponent<HUDTarget>();
                if (hudTarget != null && hudTarget.interactable && !hudTarget._hidden && hudTarget != this) return hudTarget;
            }
            return null;
        }
    }
}