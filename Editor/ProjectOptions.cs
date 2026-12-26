using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Unibugger.Editor
{
    [FilePath("ProjectSettings/Unibugger.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class ProjectOptions : ScriptableSingleton<ProjectOptions>
    {
        private const string Folder = "Packages/com.codomaster.unibugger/Runtime/Implementation/UI/";
        [SerializeField] internal PanelOptions panel = new();
        [SerializeField] internal bool development = true;
        [SerializeField] internal bool release;

        internal static StyleSheet Style => AssetDatabase.LoadAssetAtPath<StyleSheet>(Folder + "Unibugger.uss");

        internal static void CreateHost(Scene scene)
        {
            var template = AssetDatabase.LoadAssetAtPath<PanelSettings>(Folder + "UnibuggerPanel.asset");
            var style = Style;
            if (template == null || template.themeStyleSheet == null || style == null)
                throw new InvalidOperationException("Unibugger: missing UI Toolkit styles in " + Folder);

            var root = new GameObject("Unibugger");
            root.SetActive(false);
            if (scene.IsValid() && scene != root.scene)
                SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<UnibuggerHost>().Configure(template, style, instance.panel);
            root.SetActive(true);
        }

        internal void SaveChanges() => Save(true);
    }

    internal static class BuildPolicy
    {
        internal const string Force = "UNIBUGGER_FORCE";

        internal static bool IsForced(BuildTarget target, int subtarget, string[] extra = null)
        {
            var group = BuildPipeline.GetBuildTargetGroup(target);
            var platform = group == BuildTargetGroup.Standalone && subtarget == (int)StandaloneBuildSubtarget.Server
                ? NamedBuildTarget.Server : NamedBuildTarget.FromBuildTargetGroup(group);
            PlayerSettings.GetScriptingDefineSymbols(platform, out string[] symbols);
            var profile = BuildProfile.GetActiveBuildProfile();
            return HasForce(symbols) || HasForce(extra) ||
                   (profile != null && target == EditorUserBuildSettings.activeBuildTarget && HasForce(profile.scriptingDefines));
        }

        private static bool HasForce(string[] values) => values != null && Array.IndexOf(values, Force) >= 0;
    }
}
