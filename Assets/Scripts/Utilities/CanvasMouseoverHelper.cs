using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utilities
{
    public class CanvasMouseoverHelper : MonoBehaviour
    {
        void Update()
        {
            var raycaster = GetComponent<GraphicRaycaster>();
            PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
            pointerEventData.position = Input.mousePosition; // Set the position of the raycast

            // Create a list to store the results
            List<RaycastResult> results = new List<RaycastResult>();
            raycaster.Raycast(pointerEventData, results);
            var firstResult = results.FirstOrDefault();
            Debug.Log($"Raycast result: {(firstResult.gameObject == null ? "null" : firstResult.gameObject.name)}", firstResult.gameObject);
        }
    }
}