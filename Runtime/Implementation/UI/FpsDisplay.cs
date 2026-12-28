using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    // Пока панель открыта, показываем значение прямо на кнопке. В игре остаётся только текст без захвата ввода.
    internal sealed class FpsDisplay
    {
        private const int IntervalMs = 500;

        private readonly Label _overlay;
        private IVisualElementScheduledItem _sampler;
        private Button _button;
        private bool _enabled;
        private bool _windowOpen;
        private int _frame;
        private double _time;
        private int _fps;

        internal FpsDisplay(VisualElement safeArea, PanelOptions options)
        {
            _overlay = Ui.Text(safeArea, "", "ub-fps");
            // Оставляем место под уведомлением и под увеличенной зоной жеста.
            _overlay.style.top = options.position == TapPosition.TopRight ? Mathf.Max(68, options.size + 8) : 68;
            SetEnabled(options.showFps);
        }

        internal void AddButton(VisualElement header)
        {
            _button = Ui.Button(header, "", Toggle, "ub-switch");
            _button.AddToClassList("ub-fps-button");
            Refresh();
        }

        internal void SetWindowOpen(bool open)
        {
            _windowOpen = open;
            Refresh();
        }

        internal void Toggle() => SetEnabled(!_enabled);

        private void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (!enabled)
            {
                _sampler?.Pause();
                Refresh();
                return;
            }

            RestartSample();
            if (_sampler == null)
                _sampler = _overlay.schedule.Execute(Sample).Every(IntervalMs).StartingIn(IntervalMs);
            else
                _sampler.Resume();
        }

        internal void RestartSample()
        {
            if (!_enabled)
                return;
            _frame = Time.frameCount;
            _time = Time.realtimeSinceStartupAsDouble;
            _fps = -1;
            _overlay.text = "FPS On";
            Refresh();
        }

        private void Sample()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            double elapsed = now - _time;
            // После возврата из фона ближайший вызов планировщика может прийти сразу.
            if (elapsed * 1000 < IntervalMs / 2)
                return;

            int frame = Time.frameCount;
            int fps = Mathf.RoundToInt((float)((frame - _frame) / elapsed));
            _frame = frame;
            _time = now;
            if (_fps == fps)
                return;
            _fps = fps;
            _overlay.text = $"{fps} FPS";
            if (_windowOpen)
                _button.text = _overlay.text;
        }

        private void Refresh()
        {
            _overlay.Show(_enabled && !_windowOpen);
            if (_button == null)
                return;
            _button.EnableInClassList("ub-on", _enabled);
            _button.text = _enabled ? _overlay.text : "FPS Off";
        }
    }
}
