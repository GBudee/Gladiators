using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class ManaDisplay : MonoBehaviour
    {
        [SerializeField] private Text _Text;
        
        public void SetValue(int value) => _Text.text = value.ToString();
    }
}