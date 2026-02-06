using UnityEditor;
using UnityEngine;

namespace EditorUtils
{
    public class MyShortcuts : Editor
    {
        [MenuItem("GameObject/ActiveToggle _b")]
        static void ToggleActivationSelection()
        {
            Undo.RecordObjects(Selection.gameObjects, "Toggle Active");
            foreach (GameObject go in Selection.gameObjects)
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(go);
                go.SetActive(!go.activeSelf);
            }
        }
    }
}