using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public static class CheckRuntime
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void CheckRuntimeValues()
        {
            if (Object.FindObjectsByType<FPS>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Length == 0)
            {
                Application.Quit(1);   
            }
        }
    }
}