using GInput;
using State;
using UI;
using UnityEngine;

namespace Display
{
    public class BigCardView : MonoBehaviour
    {
        [SerializeField] private GameState _GameState;
        [SerializeField] private InputController _Input;
        [SerializeField] private GameObject _Container;
        [SerializeField] private BigCardDisplay _MinionDisplay;
        [SerializeField] private BigCardDisplay _HeroDisplay;
        [SerializeField] private BigCardDisplay _SpellDisplay;

        [SerializeField] private HUDButton _ScrimButton;

        void Start()
        {
            _Input.RegisterBigCardScrim(_ScrimButton);
        }
        
        public void LateUpdate()
        {
            var cardDef = _Input.ShowingBigCard != null ? Service.DefLookup.GetCardDef(_Input.ShowingBigCard.GetTag(Tag.CardDef)) : null;
            if (cardDef != null)
            {
                _Container.SetActive(true);
                
                var isLocal = _GameState.LocalPlayer == (PlayerIndex) _Input.ShowingBigCard.GetTag(Tag.Controller);
                _MinionDisplay.Show(cardDef, isLocal, cardDef.CardType == CardType.Ally);
                _HeroDisplay.Show(cardDef, isLocal, cardDef.CardType == CardType.Hero);
                _SpellDisplay.Show(cardDef, isLocal, cardDef.CardType == CardType.Spell);
            }
            else
            {
                _Container.SetActive(false);
            }
        }
    }
}