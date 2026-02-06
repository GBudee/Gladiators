using System.Collections.Generic;
using UnityEngine;

namespace Display
{
    public abstract class ZoneDisplay : MonoBehaviour
    {
        protected List<Actor> _contents = new();
        
        public void AddActor(Actor actor)
        {
            _contents.Add(actor);
        }

        public void RemoveActor(Actor actor)
        {
            _contents.Remove(actor);
        }

        protected void SortZone()
        {
            _contents.Sort((lhs, rhs) => lhs.ZonePos - rhs.ZonePos);
        }
        
        public abstract IEnumerator<float> UpdateContents(bool instant);
    }
}