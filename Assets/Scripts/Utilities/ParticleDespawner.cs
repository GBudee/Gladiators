using System;
using System.Linq;
using UnityEngine;

namespace Utilities
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticleDespawner : MonoBehaviour
    {
        private ParticleSystem _ps;
        private ParticleSystem PS
        {
            get
            {
                if (_ps == null) _ps = GetComponent<ParticleSystem>();
                return _ps;
            }
        }
        
        private void LateUpdate()
        {
            if (!PS.isPlaying && PS.GetComponentsInChildren<ParticleSystem>().All(x => !x.isPlaying))
            {
                Destroy(gameObject);
            }
        }
    }
}