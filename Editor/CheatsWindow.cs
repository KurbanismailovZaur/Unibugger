using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger.Editor
{
    internal sealed class CheatsWindow : EditorWindow
    {
        private const string StylePath = "Packages/com.codomaster.unibugger/Editor/CheatsWindow.uss";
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
            root.AddToClassList("ub-editor");
            var layout = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (layout != null && !root.styleSheets.Contains(layout))
                root.styleSheets.Add(layout);

            var header = new Toolbar();
            root.Add(header);
            var cheats = new CheatsView(!EditorApplication.isPlaying, new CheatFields());
            if (EditorApplication.isPlaying)
            {
                var tabs = Ui.Box(header, "ub-tabs");
                var button = new ToolbarButton { text = "Cheats" }.AddTo(tabs, "ub-tab");
                button.clicked += () =>
                {
                    _remote.Close();
                    Select(false);
                };

                void Select(bool remote)
                {
                    cheats.Show(!remote);
                    button.EnableInClassList("ub-active", !remote);
                    if (remote)
                        cheats.CancelConfirmations();
                    else
                        cheats.Refresh(true);
                }

                button.AddToClassList("ub-active");
                _remote = new RemoteConfigsTab(root, tabs, Select, true, new ToolbarButton(), 40);
            }
            header.Add(new VisualElement { style = { flexGrow = 1 } });
            header.Add(new ToolbarButton(SettingsWindow.Open) { text = "Settings" });
            root.Add(cheats);
        }
    }
}
