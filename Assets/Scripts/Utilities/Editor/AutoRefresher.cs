using UnityEditor;

namespace EditorUtils
{
    [InitializeOnLoadAttribute]
    public static class AutoRefresher {
     
        static AutoRefresher() {
            EditorApplication.playModeStateChanged += PlayRefresh;
        }
        
        private static void PlayRefresh(PlayModeStateChange state) {
            if(state == PlayModeStateChange.ExitingEditMode) {
                AssetDatabase.Refresh();
            }
        }
    }
}