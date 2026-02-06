using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.U2D;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class PixelPerfectCanvas : MonoBehaviour
{
    [SerializeField] private float _RelativeScale;
    [FormerlySerializedAs("_RoundDown")] [SerializeField] private bool _RoundUp;
    [SerializeField] private bool DEBUG_LogCurrentMouseoverTarget;
    
    private CanvasScaler _canvasScaler;
    private Vector2 _prevScreenSize;
    private bool _changedLastFrame;
    
    void Start()
    {
        _canvasScaler = GetComponent<CanvasScaler>();
    }
    
    void Update()
    {
        if (_changedLastFrame)
        {
            var pixelRatio = Camera.main.GetComponent<PixelPerfectCamera>().pixelRatio;
            float result = pixelRatio * _RelativeScale;
            if (_RoundUp) result = Mathf.Ceil(result);
            _canvasScaler.scaleFactor = result;
            _changedLastFrame = false;
        }
        
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);
        if (_prevScreenSize != screenSize) _changedLastFrame = true;
        _prevScreenSize = screenSize;

        if (DEBUG_LogCurrentMouseoverTarget)
        {
            PointerEventData pointerData = new PointerEventData(FindObjectOfType<EventSystem>())
            {
                position = Input.mousePosition
            };
            
            // Create a list to store all raycast results
            List<RaycastResult> results = new List<RaycastResult>();

            // Raycast using the Graphic Raycaster
            GetComponent<GraphicRaycaster>().Raycast(pointerData, results);
            if (results.Count > 0) Debug.Log(results[0].gameObject.name, results[0].gameObject);
        }
    }
}
