using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class DeckDisplay : ZoneDisplay
    {
        [SerializeField] private Text _DeckSizeText;
        [SerializeField] private Transform _DrawAnchor;
        
        public override IEnumerator<float> UpdateContents(bool instant)
        {
            SortZone();
            _DeckSizeText.text = _contents.Count.ToString();
            if (instant)
            {
                foreach (var actor in _contents)
                {
                    actor.gameObject.SetActive(false);
                    actor.transform.SetParent(_DrawAnchor);
                    actor.transform.localPosition = Vector3.zero;
                    actor.transform.localScale = Vector3.one * .1f;
                }
            }
            else
            {
                foreach (var actor in _contents)
                {
                    actor.transform.SetParent(transform);
                    if (actor.gameObject.activeSelf)
                    {
                        const float DURATION = .2f;
                        actor.transform.DOMove(_DrawAnchor.position, DURATION);
                        actor.transform.DOScale(.1f, DURATION).OnComplete(() => actor.gameObject.SetActive(false));
                        yield return Timing.WaitForSeconds(DURATION);
                    }
                }
            }
        }
    }
}