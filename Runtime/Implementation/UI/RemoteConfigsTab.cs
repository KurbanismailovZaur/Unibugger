using System;
using UnityEngine.UIElements;

namespace Unibugger
{
    // Окно редактора и панель в игре подписываются независимо. В закрытой вкладке не читаем конфиги.
    internal sealed class RemoteConfigsTab : IDisposable
    {
        private readonly VisualElement _frame;
        private readonly VisualElement _optionalTabs;
        private readonly Button _button;
        private readonly Action<bool> _select;
        private readonly int _rowHeight;
        private RemoteConfigsView _view;

        internal RemoteConfigsTab(VisualElement frame, VisualElement tabs, Action<bool> select,
            bool hideEmptyStrip = false, Button tabButton = null, int rowHeight = 64)
        {
            _frame = frame;
            _select = select;
            _rowHeight = rowHeight;
            _optionalTabs = hideEmptyStrip ? tabs : null;
            _button = (tabButton ?? new Button()).AddTo(tabs, "ub-tab");
            _button.text = "Remote Configs";
            _button.clicked += Open;
            _button.AddToClassList("ub-remote-tab");
            DebugPanel.remoteConfigsChanged += OnRemoteConfigsChangedEventHandler;
            OnRemoteConfigsChangedEventHandler();
        }

        private void OnRemoteConfigsChangedEventHandler()
        {
            bool available = DebugPanel.RemoteConfigs != null;
            _button.Show(available);
            _optionalTabs?.Show(available);
            if (_view == null)
                return;
            Close();
            if (available)
                Open();
            else
                _select(false);
        }

        internal void Open()
        {
            var source = DebugPanel.RemoteConfigs;
            if (source == null || _view != null)
                return;
            _select(true);
            _button.AddToClassList("ub-active");
            _view = new RemoteConfigsView(source, _rowHeight);
            _frame.Add(_view);
        }

        internal void Close()
        {
            if (_view == null)
                return;
            _button.RemoveFromClassList("ub-active");
            _view.Dispose();
            _view.RemoveFromHierarchy();
            _view = null;
        }

        public void Dispose()
        {
            DebugPanel.remoteConfigsChanged -= OnRemoteConfigsChangedEventHandler;
            _button.clicked -= Open;
            Close();
        }
    }
}
