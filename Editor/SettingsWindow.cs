using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger.Editor
{
    internal sealed class SettingsWindow : EditorWindow
    {
        private PanelOptions _panel;
        private HelpBox _overrideHint;
        private HelpBox _releaseWarning;

        [MenuItem("Window/Unibugger/Settings", false, 100)]
        internal static void Open() => GetWindow<SettingsWindow>("Unibugger Settings").Show();

        // Только стандартные стили редактора. Цвета, шрифты и состояния даёт тема Unity.
        public void CreateGUI()
        {
            minSize = new Vector2(340, 280);
            var root = rootVisualElement;
            root.Clear();
            _panel = ProjectOptions.instance.panel.Snapshot();
            var scroll = new ScrollView();
            root.Add(scroll);
            var content = scroll.contentContainer;
            content.style.paddingLeft = content.style.paddingRight = 5;
            content.style.paddingBottom = 6;
            Section(content, "Triple Tap");
            Field(content, new EnumField("Position", _panel.position)
            {
                tooltip = "Starting position of the bug icon. Drag it in the game to move it for this session."
            }, (Enum)_panel.position,
                v => _panel.position = (TapPosition)v);
            var size = new SliderInt("Target Size (pt)", 32, 120) { showInputField = true };
            Field(content, size, _panel.size, v => _panel.size = v);
            var interval = new Slider("Tap Interval (s)", .2f, 1f) { showInputField = true };
            Field(content, interval, _panel.interval, v =>
            {
                _panel.interval = Mathf.Round(v * 100) / 100;
                interval.SetValueWithoutNotify(_panel.interval);
            });
            Field(content, new Toggle("Open Cheats First"), _panel.startOnCheats, v => _panel.startOnCheats = v);

            Section(content, "Performance");
            Field(content, new Toggle("Show FPS on Start")
            {
                tooltip = "Show the frame rate when the game starts. The in-game FPS button affects this session only."
            }, _panel.showFps, v => _panel.showFps = v);

            Section(content, "Logs");
            Field(content, new Toggle("Error Alerts"), _panel.showErrors, v => _panel.showErrors = v);
            var count = new IntegerField("Log Capacity") { isDelayed = true, tooltip = "20 – 5000 entries" };
            Field(content, count, _panel.capacity, v =>
            {
                _panel.capacity = Mathf.Clamp(v, 20, 5000);
                count.SetValueWithoutNotify(_panel.capacity);
            });

            Section(content, "Player Builds");
            var options = ProjectOptions.instance;
            Field(content, new Toggle("Development Build"), options.development, v => options.development = v);
            Field(content, new Toggle("Release Build"), options.release, v => options.release = v);
            _overrideHint = new HelpBox("", HelpBoxMessageType.Info);
            _releaseWarning = new HelpBox("Release builds will expose logs and cheats. Distribute only to trusted users.",
                HelpBoxMessageType.Warning);
            content.Add(_overrideHint);
            content.Add(_releaseWarning);
            RefreshHints();

            var actions = new VisualElement();
            actions.style.marginTop = 6;
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.justifyContent = Justify.FlexEnd;
            actions.Add(new Button(ResetPanel) { text = "Reset Panel Settings" });
            actions.Add(new Button(CheatsWindow.Open) { text = "Open Cheats" });
            content.Add(actions);
        }

        private static void Section(VisualElement parent, string title)
        {
            var label = new Label(title);
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.marginTop = 8;
            label.style.marginBottom = 3;
            parent.Add(label);
        }

        private void OnFocus() => RefreshHints();

        private void RefreshHints()
        {
            if (_overrideHint == null)
                return;
            bool forced = BuildPolicy.IsForced(EditorUserBuildSettings.activeBuildTarget,
                (int)EditorUserBuildSettings.standaloneBuildSubtarget);
            _overrideHint.text = forced
                ? "UNIBUGGER_FORCE is active. Both builds include the panel."
                : "Settings apply on the next launch. Add UNIBUGGER_FORCE to Scripting Define Symbols to include the panel in every build.";
            _releaseWarning.style.display = ProjectOptions.instance.release || forced
                ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void ResetPanel()
        {
            ProjectOptions.instance.panel = new PanelOptions();
            ProjectOptions.instance.SaveChanges();
            CreateGUI();
        }

        private void Field<T>(VisualElement parent, BaseField<T> field, T value, Action<T> change)
        {
            field.AddToClassList(BaseField<T>.alignedFieldUssClassName);
            field.SetValueWithoutNotify(value);
            field.RegisterValueChangedCallback(e =>
            {
                change(e.newValue);
                ProjectOptions.instance.panel = _panel.Snapshot();
                ProjectOptions.instance.SaveChanges();
                RefreshHints();
            });
            parent.Add(field);
        }
    }
}
