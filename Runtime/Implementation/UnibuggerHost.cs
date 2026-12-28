using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    [DefaultExecutionOrder(-30000)]
    [AddComponentMenu("")]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class UnibuggerHost : MonoBehaviour
    {
        private static LogBuffer _buffer;
        internal static UnibuggerHost Current { get; private set; }

        [SerializeField] private PanelSettings _template;
        [SerializeField] private StyleSheet _style;
        [SerializeField] private PanelOptions _options;

        private PanelSettings _settings;
        private VisualElement _root;
        private VisualElement _safe;
        private VisualElement _shade;
        private PanelOverlay _overlay;
        private Button _logsButton;
        private Button _cheatsButton;
        private LogsView _logs;
        private CheatsView _cheats;
        private RemoteConfigsTab _remote;
        private int _unread = -1;
        private Rect _lastArea;
        private Vector2Int _screen;
        internal bool IsOpen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void StartSession()
        {
            Current = null;
            DebugPanel.Reset();
            CheatCatalog.Reset();
            if (_buffer != null)
                Application.logMessageReceivedThreaded -= _buffer.Add;
            if (Application.isBatchMode)
                return;
            DebugPanel.register = CheatCatalog.Register;
            DebugPanel.unregister = CheatCatalog.Unregister;
            _buffer = new LogBuffer(500);
            Application.logMessageReceivedThreaded += _buffer.Add;
            Application.quitting -= EndSession;
            Application.quitting += EndSession;
        }

        private static void EndSession()
        {
            Application.quitting -= EndSession;
            DebugPanel.Reset();
            if (_buffer != null)
                Application.logMessageReceivedThreaded -= _buffer.Add;
            CheatCatalog.Reset();
        }

#if UNITY_EDITOR
        internal void Configure(PanelSettings template, StyleSheet style, PanelOptions options)
        {
            _template = template;
            _style = style;
            _options = options.Snapshot();
        }
#endif

        private void Awake()
        {
            if (Current != null || Application.isBatchMode)
            {
                Destroy(gameObject);
                return;
            }

            Current = this;
            DebugPanel.open = Open;
            DebugPanel.openRemoteConfigs = OpenRemoteConfigs;
            DebugPanel.close = Close;
            DebugPanel.hitTest = HitTest;
            DontDestroyOnLoad(gameObject);
            _buffer.SetCapacity(_options.capacity);
            _settings = Instantiate(_template);
            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = _settings;
            _root = document.rootVisualElement;
            _root.pickingMode = PickingMode.Ignore;
            _root.AddToClassList("ub");
            _root.styleSheets.Add(_style);

            _safe = Ui.Box(_root, "ub-safe");
            _safe.pickingMode = PickingMode.Ignore;
            _overlay = new PanelOverlay(_safe, _options, Open, () => _buffer.Acknowledge());
            _root.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Escape && IsOpen)
                    Close();
            });
            Resize();
        }

        private bool HitTest(Vector2 screenPosition)
        {
            if (_root?.panel == null)
                return false;

            if (_overlay.Held)
                return true;

            screenPosition.y = Screen.height - screenPosition.y;
            var point = RuntimePanelUtils.ScreenToPanel(_root.panel, screenPosition);
            return _root.panel.Pick(point) != null;
        }

        private void Resize()
        {
            var screen = new Vector2Int(Screen.width, Screen.height);
            var area = Screen.safeArea;
            if (screen == _screen && area == _lastArea)
                return;
            _screen = screen;
            _lastArea = area;
            if (area.width < 1 || area.height < 1)
                area = new Rect(0, 0, screen.x, screen.y);
            float scale = Mathf.Clamp(Mathf.Min(area.width / 390, area.height / 360), 0.6f, 3.5f);
            _settings.scale = scale;
            _safe.style.left = area.xMin / scale;
            _safe.style.top = (screen.y - area.yMax) / scale;
            _safe.style.right = (screen.x - area.xMax) / scale;
            _safe.style.bottom = area.yMin / scale;
            _overlay.Resize(area.size / scale);
        }

        private void Update()
        {
            if (Current != this)
                return;
            Resize();
            if (!IsOpen)
                _overlay.Advance(Time.unscaledDeltaTime);
            int unread = _buffer.Unread;
            if (_unread == unread)
                return;
            _unread = unread;
            UpdateNotification();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                _overlay?.Cancel();
            else
                _overlay?.Fps.RestartSample();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                _overlay?.Cancel();
        }

        private void UpdateNotification()
        {
            bool notify = _options.showErrors && _unread > 0;
            _overlay.ShowAlert(notify && !IsOpen ? _unread : 0);
            if (_logsButton != null)
                _logsButton.text = notify ? $"Logs  ({_unread})" : "Logs";
        }

        private void CreateWindow()
        {
            _shade = new VisualElement();
            _shade.AddToClassList("ub-shade");
            _root.Insert(0, _shade);
            var frame = Ui.Box(_safe, "ub-window");
            var header = Ui.Box(frame, "ub-header");
            Ui.Text(header, "Unibugger", "ub-title");
            _overlay.Fps.AddButton(header);
            Ui.Button(header, "Close", Close, "ub-close");
            var tabs = Ui.Box(frame, "ub-tabs");
            _logsButton = Ui.Button(tabs, "Logs", () => Open(false), "ub-tab");
            _cheatsButton = Ui.Button(tabs, "Cheats", () => Open(true), "ub-tab");
            _remote = new RemoteConfigsTab(frame, tabs, SelectRemoteConfigs);
            _logs = new LogsView(_buffer);
            frame.Add(_logs);
        }

        private void ShowWindow()
        {
            if (_shade == null)
                CreateWindow();
            IsOpen = DebugPanel.IsOpen = true;
            _overlay.SetWindowOpen(true);
            _shade.Show(true);
            _logs.parent.Show(true);
        }

        private void OpenRemoteConfigs()
        {
            ShowWindow();
            _remote.Open();
            UpdateNotification();
        }

        private void SelectRemoteConfigs(bool selected)
        {
            if (!selected)
            {
                Open(true);
                return;
            }

            _cheats?.CancelConfirmations();
            _cheats?.Show(false);
            _logs.Show(false);
            _logsButton.RemoveFromClassList("ub-active");
            _cheatsButton.RemoveFromClassList("ub-active");
        }

        internal void Open(bool cheats)
        {
            ShowWindow();
            _remote.Close();
            _logs.Show(!cheats);
            _cheats?.Show(cheats);
            _logsButton.EnableInClassList("ub-active", !cheats);
            _cheatsButton.EnableInClassList("ub-active", cheats);
            if (cheats)
            {
                if (_cheats == null)
                {
                    _cheats = new CheatsView(false);
                    _logs.parent.Add(_cheats);
                }
                else
                    _cheats.Refresh(true);
            }
            else
            {
                _cheats?.CancelConfirmations();
                var latest = _buffer.Acknowledge();
                if (_options.showErrors && latest.HasValue)
                    _logs.ShowError(latest.Value);
                else
                    _logs.Refresh();
            }
            _unread = _buffer.Unread;
            UpdateNotification();
        }

        internal void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = DebugPanel.IsOpen = false;
            _overlay.SetWindowOpen(false);
            DebugPanel.closedFrame = Time.frameCount;
            _remote.Close();
            _cheats?.CancelConfirmations();
            _cheats?.Show(false);
            _logs.Show(false);
            _shade.Show(false);
            _logs.parent.Show(false);
            _unread = _buffer.Unread;
            UpdateNotification();
        }

        private void OnDestroy()
        {
            if (Current != this)
                return;
            Current = null;
            _remote?.Dispose();
            DebugPanel.open = null;
            DebugPanel.openRemoteConfigs = null;
            DebugPanel.close = null;
            DebugPanel.hitTest = null;
            DebugPanel.IsOpen = false;
            if (_settings != null)
                Destroy(_settings);
        }
    }
}
