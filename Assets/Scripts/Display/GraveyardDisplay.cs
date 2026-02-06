using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;

namespace Display
{
    public class GraveyardDisplay : ZoneDisplay
    {
        [SerializeField] private ParticleSystem _DeathParticle;
        
        public override IEnumerator<float> UpdateContents(bool instant)
        {
            bool anyDied = false;
            const float DURATION = .25f;
            foreach (var actor in _contents)
            {
                if (actor.MovedThisFrame)
                {
                    actor.transform.SetParent(transform);
                    DOTween.Sequence()
                        .AppendCallback(() => Instantiate(_DeathParticle, actor.transform.position, Quaternion.identity, transform))
                        .AppendInterval(.2f)
                        .AppendCallback(() => actor.gameObject.SetActive(false));
                    anyDied = true;
                    
                    actor.MovedThisFrame = false;
                }
            }
            
            if (anyDied) yield return Timing.WaitForSeconds(DURATION);
        }
    }
}