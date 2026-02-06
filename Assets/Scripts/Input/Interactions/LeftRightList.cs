using System.Collections.Generic;
using Lean.Pool;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace UI
{
    public class LeftRightList : MonoBehaviour
    {
        [SerializeField] private RectTransform prefab_TextElement;
        [SerializeField] private RectTransform prefab_TextIconElement;
        [SerializeField] private RectTransform _LeftContainer;
        [SerializeField] private RectTransform _RightContainer;
        [SerializeField] private List<RectTransform> _LeftContents;
        [SerializeField] private List<RectTransform> _RightContents;
        
        void Show(IEnumerable<string> left, IEnumerable<string> right)
        {
            DisplayUtility.MatchCollection(_LeftContents, left, spawnAction: () => LeanPool.Spawn(prefab_TextElement, _LeftContainer)
                , updateAction: (s, t) => t.GetComponent<Text>().text = s);
            DisplayUtility.MatchCollection(_RightContents, right, spawnAction: () => LeanPool.Spawn(prefab_TextElement, _RightContainer)
                , updateAction: (s, t) => t.GetComponent<Text>().text = s);
        }
        
        void Show(IEnumerable<string> left, IEnumerable<(string text, Sprite icon, Color color)> right)
        {
            DisplayUtility.MatchCollection(_LeftContents, left, spawnAction: () => LeanPool.Spawn(prefab_TextElement, _LeftContainer)
                , updateAction: (s, t) => t.GetComponent<Text>().text = s);
            DisplayUtility.MatchCollection(_RightContents, right, spawnAction: () => LeanPool.Spawn(prefab_TextIconElement, _RightContainer)
                , updateAction: (s, t) =>
                {
                    t.GetComponentInChildren<Text>().text = s.text;
                    t.GetComponentInChildren<Text>().color = s.color;
                    t.GetComponentInChildren<Image>().sprite = s.icon;
                    t.GetComponentInChildren<Image>().color = s.color;
                });
        }
    }
}