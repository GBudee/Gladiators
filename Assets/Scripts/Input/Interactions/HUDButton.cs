using System.Collections.Generic;
using System.Linq;
using MPUIKIT;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class HUDButton : Button, IHUDSelectable
    {
        [System.Serializable]
        public struct StateVisuals
        {
            public Sprite Sprite;
            public Color Color;
            public IHUDSelectable.State State;
        }

        [Header("HUD Button")] 
        [SerializeField] private bool _DefaultSelected;
        [SerializeField] private bool _MaskRaycasts;
        [SerializeField] private Image _Foreground;
        [SerializeField] private List<StateVisuals> _ForegroundSprites;
        [SerializeField] private Image _Background;
        [SerializeField] private List<StateVisuals> _BackgroundSprites;
        [SerializeField] private Image _DisableScrim;
        [SerializeField] private Text _Text;
        
        public Text Text => _Text;
        
        public event System.Action<IHUDSelectable.State> OnStateTransition;
        public IHUDSelectable.State CurrentState { get; private set; }
        
        private SelectionState _prevState;
        private bool _forceSelected;
        
        protected override void Awake()
        {
            _prevState = currentSelectionState;
            if (_MaskRaycasts) image.alphaHitTestMinimumThreshold = .5f;
            base.Awake();
        }
        
        public void ForceSelected(bool value)
        {
            _forceSelected = value;
            DoStateTransition(currentSelectionState, false);
        }
        
        public void SetText(string value) => _Text.text = value;
        
        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            CurrentState = (IHUDSelectable.State) state;
            OnStateTransition?.Invoke(CurrentState);

            if (!Application.isPlaying) _forceSelected = _DefaultSelected;
            var newState = _forceSelected ? SelectionState.Selected : state;
            
            if (_DisableScrim != null) _DisableScrim.gameObject.SetActive(newState == SelectionState.Disabled);
            //if (_prevState == SelectionState.Normal && newState == SelectionState.Highlighted) Service.AudioController.Play("ButtonHover");
            
            // *** CUSTOM TRANSITION VISUALS ***
            void UpdateStateVisuals(Image target, List<StateVisuals> visuals)
            {
                var intendedVisual = visuals.FirstOrDefault(x => x.State == (IHUDSelectable.State)newState);
                if (intendedVisual.Sprite == null) intendedVisual = visuals[0];
                target.sprite = intendedVisual.Sprite;
                target.color = intendedVisual.Color;
            }
            if (_Foreground != null && _ForegroundSprites.Count > 0) UpdateStateVisuals(_Foreground, _ForegroundSprites);
            if (_Background != null && _BackgroundSprites.Count > 0) UpdateStateVisuals(_Background, _BackgroundSprites);
            if (_Text != null) _Text.rectTransform.anchoredPosition = newState is SelectionState.Pressed or SelectionState.Selected ? Vector2.zero : new Vector2(0, 1);
            
            base.DoStateTransition(newState, instant);
            _prevState = newState;
        }
        
        public void SetListener(System.Action action)
        {
            onClick.RemoveAllListeners();
            //onClick.AddListener(() => Service.AudioController.Play("ButtonClick"));
            onClick.AddListener(action.Invoke);
        }
        
        public void ClearListener()
        {
            onClick.RemoveAllListeners();
        }
    }
}