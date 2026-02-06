using State;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class BigCardDisplay : MonoBehaviour
    {
        [SerializeField] private Image _Illustration;
        [SerializeField] private Image _Tint;
        [SerializeField] private Color _LocalTint;
        [SerializeField] private Color _RemoteTint;
        [SerializeField] private Text _CardName;
        [SerializeField] private Text _Description;
        [SerializeField] private Text _Cost;
        [SerializeField] private Text _Power;
        [SerializeField] private Text _Health;
        
        public void Show(CardDef cardDef, bool isLocal, bool show)
        {
            gameObject.SetActive(show);
            if (!show) return;
            
            if (cardDef.Sprite != null) _Illustration.sprite = cardDef.Sprite;
            _CardName.text = cardDef.Name;
            _Description.text = cardDef.Description;
            if (_Cost != null) _Cost.text = cardDef.Cost.ToString();
            if (_Power != null) _Power.text = cardDef.Power.ToString();
            if (_Health != null) _Health.text = cardDef.Armor.ToString();
            
            _Tint.color = isLocal ? _LocalTint : _RemoteTint;
        }
    }
}