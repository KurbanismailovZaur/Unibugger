using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    // Координирует только элементы, видимые поверх игры при закрытой панели.
    internal sealed class PanelOverlay
    {
        private readonly TapTarget _target;
        private readonly VisualElement _alert;
        private readonly Button _notice;
        private bool _showAlert;

        internal FpsDisplay Fps { get; }
        internal bool Held => _target.Held || Fps.Held;

        internal PanelOverlay(VisualElement safe, PanelOptions options, Action<bool> open, Action dismiss)
        {
            _alert = Ui.Box(safe, "ub-alert");
            _notice = Ui.Button(_alert, "", () => open(false), "ub-notice");
            Ui.Button(_alert, "×", dismiss, "ub-dismiss");
            _alert.Show(false);

            _target = new TapTarget(options, () => open(options.startOnCheats));
            safe.Add(_target);
            Fps = new FpsDisplay(safe, options);
            _target.Neighbor = Fps;
            Fps.Neighbor = _target;
        }

        private void PlaceAlert()
        {
            // Отступаем вниз только там, где кнопка перекрыла бы текст или крестик.
            var rect = _alert.layout;
            if (!(rect.width > 0 && rect.height > 0))
                return;
            var first = _target.Bounds;
            var second = Fps.Bounds;
            if (first.y > second.y)
                (first, second) = (second, first);
            rect.y = 10;
            if (first.Overlaps(rect))
                rect.y = first.yMax + 6;
            if (second.Overlaps(rect))
                rect.y = second.yMax + 6;
            float y = Mathf.Clamp(rect.y, 0, Mathf.Max(0, _alert.parent.layout.height - rect.height));
            if (!Mathf.Approximately(_alert.style.top.value.value, y))
                _alert.style.top = y;
        }

        internal void Resize(Vector2 size)
        {
            _target.Resize(size);
            Fps.Resize(size);
            Fps.Settle();
        }

        internal void Cancel()
        {
            _target.Cancel();
            Fps.Cancel();
            Fps.Settle();
        }

        internal void SetWindowOpen(bool open)
        {
            _target.SetVisible(!open);
            Fps.SetWindowOpen(open);
        }

        internal void ShowAlert(int unread)
        {
            _showAlert = unread > 0;
            _alert.Show(_showAlert);
            if (_showAlert)
                _notice.text = unread == 1 ? "1 error  ·  View logs" : $"{unread} errors  ·  View logs";
        }

        internal void Advance(float seconds)
        {
            _target.Advance(seconds);
            Fps.Advance(seconds);
            if (_showAlert)
                PlaceAlert();
        }
    }
}
