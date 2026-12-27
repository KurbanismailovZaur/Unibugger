using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger.Editor
{
    internal sealed class CheatsWindow : EditorWindow
    {
        private RemoteConfigsTab _remote;

        [MenuItem("Window/Unibugger/Cheats", false, 101)]
        internal static void Open() => GetWindow<CheatsWindow>("Unibugger Cheats").Show();

        private void OnEnable() => EditorApplication.playModeStateChanged += OnPlayModeStateChangedEventHandler;

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChangedEventHandler;
            DisposeRemoteTab();
        }

        private void DisposeRemoteTab()
        {
            _remote?.Dispose();
            _remote = null;
        }

        private void OnPlayModeStateChangedEventHandler(PlayModeStateChange state)
        {
            if (state is PlayModeStateChange.EnteredPlayMode or PlayModeStateChange.EnteredEditMode)
                CreateGUI();
            else
            {
                DisposeRemoteTab();
                rootVisualElement.Clear();
            }
        }

        public void CreateGUI()
        {
            DisposeRemoteTab();
            minSize = new Vector2(320, 300);
            var root = rootVisualElement;
            root.Clear();
            root.AddToClassList("ub");
            root.AddToClassList("ub-editor");
            if (!root.styleSheets.Contains(ProjectOptions.Style))
                root.styleSheets.Add(ProjectOptions.Style);
            var header = Ui.Box(root, "ub-header");
            var title = Ui.Text(header, "Cheats", "ub-title");
            Ui.Button(header, "Settings", SettingsWindow.Open, "ub-close");
            var cheats = new CheatsView(!EditorApplication.isPlaying);
            if (EditorApplication.isPlaying)
            {
                var tabs = Ui.Box(root, "ub-tabs");
                var button = new Button { text = "Cheats" }.AddTo(tabs, "ub-tab");
                button.clicked += () =>
                {
                    _remote.Close();
                    Select(false);
                };

                void Select(bool remote)
                {
                    title.text = remote ? "Remote Configs" : "Cheats";
                    cheats.Show(!remote);
                    button.EnableInClassList("ub-active", !remote);
                    if (remote)
                        cheats.CancelConfirmations();
                    else
                        cheats.Refresh(true);
                }

                button.AddToClassList("ub-active");
                _remote = new RemoteConfigsTab(root, tabs, Select, true);
            }
            root.Add(cheats);
        }
    }
}
