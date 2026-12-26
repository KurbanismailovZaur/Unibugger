using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal sealed class TapTarget : VisualElement
    {
        private readonly TapSequence _sequence = new();
        private readonly Action _open;
        private readonly float _interval;
        private int _pointer = -1;
        private Vector2 _start;
        private double _down;

        internal TapTarget(PanelOptions options, Action open)
        {
            _open = open;
            _interval = options.interval;
            name = "UnibuggerTapTarget";
            style.position = Position.Absolute;
            int size = options.size;
            style.width = style.height = size;
            var anchor = options.position;
            if (anchor is TapPosition.TopLeft or TapPosition.MiddleLeft or TapPosition.BottomLeft)
                style.left = 0;
            else if (anchor is TapPosition.TopRight or TapPosition.MiddleRight or TapPosition.BottomRight)
                style.right = 0;
            else
            {
                style.left = Length.Percent(50);
                style.marginLeft = -size / 2f;
            }

            if (anchor is TapPosition.TopLeft or TapPosition.TopCenter or TapPosition.TopRight)
                style.top = 0;
            else if (anchor is TapPosition.BottomLeft or TapPosition.BottomCenter or TapPosition.BottomRight)
                style.bottom = 0;
            else
            {
                style.top = Length.Percent(50);
                style.marginTop = -size / 2f;
            }

            if (options.showTarget)
                Ui.Text(this, "•••", "ub-marker");
            RegisterCallback<PointerDownEvent>(Begin);
            RegisterCallback<PointerMoveEvent>(Move);
            RegisterCallback<PointerUpEvent>(End);
            RegisterCallback<PointerCancelEvent>(_ => Reset());
            RegisterCallback<PointerCaptureOutEvent>(e =>
            {
                if (_pointer == e.pointerId)
                    Reset();
            });
        }

        private void Begin(PointerDownEvent e)
        {
            if (_pointer >= 0 || !e.isPrimary || e.button != 0)
            {
                Reset();
                return;
            }

            _pointer = e.pointerId;
            _start = e.position;
            _down = Time.realtimeSinceStartupAsDouble;
            this.CapturePointer(_pointer);
            e.StopPropagation();
        }

        private void Move(PointerMoveEvent e)
        {
            if (_pointer == e.pointerId && ((Vector2)e.position - _start).sqrMagnitude > 18 * 18)
                Reset();
        }

        private void End(PointerUpEvent e)
        {
            if (_pointer != e.pointerId)
                return;
            e.StopPropagation();
            double now = Time.realtimeSinceStartupAsDouble;
            if (e.button != 0 || now - _down > 0.5 || !worldBound.Contains(e.position)
                || ((Vector2)e.position - _start).sqrMagnitude > 18 * 18)
            {
                Reset();
                return;
            }

            _pointer = -1;
            this.ReleasePointer(e.pointerId);
            if (_sequence.Tap(now, _interval))
                _open();
        }

        internal void Reset()
        {
            _sequence.Reset();
            int id = _pointer;
            _pointer = -1;
            if (id >= 0)
                this.ReleasePointer(id);
        }
    }
}
