using CustomUtility;
using UnityEngine;
using CustomUtility.Editor;
namespace DefaultNamespace
{
    public static class Check
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CheckSystems()
        {
            #if UNITY_EDITOR
            if (UnityEngine.GameObject.FindObjectsByType<FPS>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Length == 0)
            {
                Logging.LogRegularStringMessage("Unable to find any FPS components in the scene.", ErrorSeverity.FatalError);
                BuildCancel.PreventBuild();
            }
            #endif
        }
    }
}