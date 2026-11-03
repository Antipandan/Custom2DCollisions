using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CustomUtility.Editor
{
    public sealed class BuildCancel : IPreprocessBuildWithReport
    {
        public static bool stopBuild = false;
        public int callbackOrder { get => 0; }
        public void OnPreprocessBuild(BuildReport report)
        {
            if (stopBuild)
            {
                throw new BuildFailedException("Build Failed Manually");
            }
        }
    }
}