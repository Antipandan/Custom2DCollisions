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
            if (Object.FindObjectsByType<FPS>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Length == 0)
            {
                const string message = "Unable to find any FPS components in the scene.";
                Logging.LogRegularStringMessage(message, ErrorSeverity.FatalError);
                ErrorHandling.PreventEnteringPlayMode(message);
                BuildCancel.PreventBuild();
            }
            else
            {
                Logging.LogRegularStringMessage("All good!");
            }
            #endif
        }
    }
}