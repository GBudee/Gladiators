using UnityEngine;
using UnityEngine.UI;

namespace Display
{
    public class ArrowEffect : MonoBehaviour
    {
        [SerializeField] private RectTransform _Stem;
        [SerializeField] private RectTransform _Head;
        
        public void Show(Vector2 originPos, Vector2 destPos)
        {
            gameObject.SetActive(true);
            
            // Orient arrow
            var vec = destPos - originPos;
            var orientation = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;
            _Head.rotation = Quaternion.Euler(0, 0, orientation - 90f);
            _Stem.rotation = Quaternion.Euler(0, 0, orientation - 180f);
            
            // Position arrow
            const float HEAD_SIZE = 7f;
            var localVec = transform.InverseTransformVector(vec);
            var localLength = localVec.magnitude - HEAD_SIZE;
            var effectiveDest = transform.TransformPoint(transform.InverseTransformPoint(originPos) + localLength * localVec.normalized);
            _Head.position = effectiveDest;
            _Stem.position = effectiveDest;
            _Stem.sizeDelta = new Vector2(localLength, 2f);
            
            // TODO: Update shadow direction of arrow
            _Head.GetComponent<Shadow>().effectDistance = _Head.InverseTransformVector(new Vector2(.5f, -.5f));
            _Stem.GetComponent<Shadow>().effectDistance = _Stem.InverseTransformVector(new Vector2(.5f, -.5f));
        }
        
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}