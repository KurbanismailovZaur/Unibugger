using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unibugger.Editor
{
    // В Player включаем тему и стили через копию первой сцены для сборки.
    // Исходные сцены проекта и список Preloaded Assets не меняются.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class Bootstrap : BuildPlayerProcessor, IProcessSceneWithReport, IFilterBuildAssemblies
    {
        private static string _firstScene;
        internal static string[] Assemblies { get; private set; }
        internal static bool Enabled { get; private set; }
        public override int callbackOrder => -30000;

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChangedEventHandler;
            EditorApplication.playModeStateChanged += OnPlayModeStateChangedEventHandler;
        }

        private static void OnPlayModeStateChangedEventHandler(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && !Application.isBatchMode &&
                UnibuggerHost.Current == null)
                ProjectOptions.CreateHost(default);
            if (state == PlayModeStateChange.EnteredEditMode)
                CheatCatalog.Reset();
        }

        public override void PrepareForBuild(BuildPlayerContext context)
        {
            var build = context.BuildPlayerOptions;
            Assemblies = null;
            var options = ProjectOptions.instance;
            Enabled = BuildPolicy.IsForced(build.target, build.subtarget, build.extraScriptingDefines) ||
                ((build.options & BuildOptions.Development) != 0 ? options.development : options.release);
            _firstScene = build.scenes?.FirstOrDefault();
        }

        public string[] OnFilterAssemblies(BuildOptions buildOptions, string[] assemblies)
        {
            Assemblies = assemblies;
            return Enabled ? assemblies : assemblies.Where(path =>
                Path.GetFileName(path) != "Unibugger.Runtime.dll").ToArray();
        }

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null || !BuildPipeline.isBuildingPlayer || !Enabled)
                return;
            if (string.IsNullOrEmpty(_firstScene) ? scene.buildIndex == 0 : scene.path == _firstScene)
                ProjectOptions.CreateHost(scene);
        }
    }
}
