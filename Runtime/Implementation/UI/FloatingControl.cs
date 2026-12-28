using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal abstract class FloatingControl : VisualElement
    {
        private const float DragThreshold = 8;
        private readonly FloatingMotion _motion;
        private int _pointer = -1;
        private Vector2 _down;
        private Vector2 _origin;
        private Vector2 _last;
        private double _started;
        private double _lastMove;
        private bool _dragged;

        internal FloatingControl Neighbor { private get; set; }
        internal bool Held => _pointer >= 0;
        internal Rect Bounds => style.display.value == DisplayStyle.None ? default : _motion.Bounds;
        protected bool Active => Held || _motion.Moving;

        protected FloatingControl(Vector2 size, Vector2 anchor, Vector2 offset)
        {
            _motion = new FloatingMotion(size, anchor, offset);
            usageHints = UsageHints.DynamicTransform;
            style.position = Position.Absolute;
            style.top = style.left = 0;
            style.overflow = Overflow.Hidden;
            RegisterCallback<PointerDownEvent>(Begin);
            RegisterCallback<PointerMoveEvent>(Move);
            RegisterCallback<PointerUpEvent>(End);
            RegisterCallback<PointerCancelEvent>(e => CancelPointer(e.pointerId));
            RegisterCallback<PointerCaptureOutEvent>(e => CancelPointer(e.pointerId));
        }

        internal void Resize(Vector2 area)
        {
            Cancel();
            _motion.Resize(area);
            style.width = _motion.Size.x;
            style.height = _motion.Size.y;
            ApplyPosition();
        }

        internal void SetVisible(bool show)
        {
            if (!show)
                Cancel();
            this.Show(show);
            if (show)
                Settle();
        }

        internal void Cancel()
        {
            _motion.Stop();
            Release();
            OnInterrupted();
        }

        internal virtual void Advance(float seconds)
        {
            if (Held || !_motion.Moving)
                return;
            _motion.Advance(seconds);
            Settle();
        }

        internal void Settle()
        {
            if (Neighbor != null)
                _motion.Separate(Neighbor.Bounds);
            ApplyPosition();
        }

        internal virtual void OnPress(bool moving) { }
        internal virtual void OnTap() { }
        internal virtual void OnInterrupted() { }

        private void Begin(PointerDownEvent e)
        {
            if (Held || !e.isPrimary || e.button != 0)
            {
                OnInterrupted();
                return;
            }

            _pointer = e.pointerId;
            _down = _last = e.position;
            _origin = _motion.Position;
            _started = _lastMove = Time.realtimeSinceStartupAsDouble;
            _dragged = false;
            OnPress(_motion.Moving);
            _motion.Stop();
            BringToFront();
            this.CapturePointer(_pointer);
            e.StopPropagation();
        }

        private void Move(PointerMoveEvent e)
        {
            if (_pointer != e.pointerId)
                return;
            e.StopPropagation();
            DragTo(e.position, Time.realtimeSinceStartupAsDouble);
        }

        private void DragTo(Vector2 point, double now)
        {
            var delta = point - _down;
            if (point == _last || (!_dragged && delta.sqrMagnitude <= DragThreshold * DragThreshold))
                return;
            if (!_dragged)
            {
                _dragged = true;
                OnInterrupted();
            }
            _motion.Drag(_origin + delta, (float)(now - _lastMove));
            _last = point;
            _lastMove = now;
            ApplyPosition();
        }

        private void End(PointerUpEvent e)
        {
            if (_pointer != e.pointerId)
                return;
            e.StopPropagation();
            double now = Time.realtimeSinceStartupAsDouble;
            DragTo(e.position, now);
            Release();
            if (_dragged)
            {
                _motion.Release((float)(now - _lastMove));
                Settle();
            }
            else if (e.button == 0 && now - _started <= 0.5 && worldBound.Contains(e.position))
                OnTap();
            else
                OnInterrupted();
        }

        private void Release()
        {
            if (!Held)
                return;
            int id = _pointer;
            _pointer = -1;
            this.ReleasePointer(id);
        }

        private void CancelPointer(int pointerId)
        {
            if (pointerId != _pointer)
                return;
            Cancel();
            Settle();
        }

        private void ApplyPosition() =>
            style.translate = new Translate(_motion.Position.x, _motion.Position.y);
    }
}
