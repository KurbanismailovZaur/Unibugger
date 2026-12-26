using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger.Editor
{
    internal sealed class CheatsWindow : EditorWindow
    {
        [MenuItem("Window/Unibugger/Cheats", false, 101)]
        internal static void Open() => GetWindow<CheatsWindow>("Unibugger Cheats").Show();

        private void OnEnable() => EditorApplication.playModeStateChanged += OnPlayModeStateChangedEventHandler;
        private void OnDisable() => EditorApplication.playModeStateChanged -= OnPlayModeStateChangedEventHandler;

        private void OnPlayModeStateChangedEventHandler(PlayModeStateChange state)
        {
            if (state is PlayModeStateChange.EnteredPlayMode or PlayModeStateChange.EnteredEditMode)
                CreateGUI();
            else
                rootVisualElement.Clear();
        }

        public void CreateGUI()
        {
            minSize = new Vector2(320, 240);
            var root = rootVisualElement;
            root.Clear();
            root.AddToClassList("ub");
            root.AddToClassList("ub-editor");
            if (!root.styleSheets.Contains(ProjectOptions.Style))
                root.styleSheets.Add(ProjectOptions.Style);
            var header = Ui.Box(root, "ub-header");
            Ui.Text(header, "Cheats", "ub-title");
            Ui.Button(header, "Settings", SettingsWindow.Open, "ub-close");
            root.Add(new CheatsView(!EditorApplication.isPlaying));
        }
    }
}
