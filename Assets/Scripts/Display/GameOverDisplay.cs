using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class GameOverDisplay : MonoBehaviour
    {
        [SerializeField] private Text _Text;

        public void Show(bool youWon)
        {
            gameObject.SetActive(true);
            _Text.text = youWon ? "Game Over\nYou Won" : "Game Over\nYou Lost";
        }
    }
}