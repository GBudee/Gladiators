using System.Collections.Generic;
using DG.Tweening;
using MEC;
using State;
using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class HandDisplay : ZoneDisplay
    {
        [SerializeField] private bool _ShowCards;
        [SerializeField] private Text _Text;
        [SerializeField] private List<Transform> _DisplayAnchors;

        void Start()
        {
            foreach (var element in _DisplayAnchors) element.gameObject.SetActive(false);
        }
        
        public override IEnumerator<float> UpdateContents(bool instant)
        {
            SortZone();
            
            if (_ShowCards)
            {
                const float DURATION = .25f;
                int index = 0;
                foreach (var actor in _contents)
                {
                    actor.gameObject.SetActive(true);
                    actor.ShowCard(true);
                    actor.ShowCost(true);
                    actor.transform.SetParent(transform);
                    actor.transform.SetSiblingIndex(index >= 4 ? index - 4 : index);
                    if (instant)
                    {
                        actor.transform.position = _DisplayAnchors[index].position;
                        actor.transform.localScale = Vector3.one * 1f;
                    }
                    else
                    {
                        actor.transform.DOMove(_DisplayAnchors[index].position, DURATION).SetEase(Ease.OutQuad);
                        actor.transform.DOScale(1f, DURATION * .5f);
                    }
                    
                    index++;
                }
                
                if (!instant) yield return Timing.WaitForSeconds(DURATION);
            }
            else
            {
                _Text.text = _contents.Count.ToString();
                foreach (var actor in _contents)
                {
                    actor.gameObject.SetActive(false);
                    actor.transform.SetParent(transform);
                    actor.transform.localScale = Vector3.one * .1f;
                    actor.transform.localPosition = Vector3.zero;
                }
            }
        }
    }
}