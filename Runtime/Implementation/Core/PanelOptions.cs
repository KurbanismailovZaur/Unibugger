using System;
using UnityEngine;

namespace Unibugger
{
    internal enum TapPosition
    {
        TopLeft, TopCenter, TopRight, MiddleLeft, MiddleRight, BottomLeft, BottomCenter, BottomRight
    }

    [Serializable]
    internal sealed class PanelOptions
    {
        public TapPosition position = TapPosition.TopLeft;
        public int size = 56;
        public float interval = 0.45f;
        public int capacity = 500;
        public bool showErrors = true;
        public bool showFps;
        public bool showTarget;
        public bool startOnCheats;

        internal PanelOptions Snapshot() => new()
        {
            position = Enum.IsDefined(typeof(TapPosition), position) ? position : TapPosition.TopLeft,
            size = Mathf.Clamp(size, 32, 120),
            interval = Mathf.Clamp(interval, 0.2f, 1),
            capacity = Mathf.Clamp(capacity, 20, 5000),
            showErrors = showErrors,
            showFps = showFps,
            showTarget = showTarget,
            startOnCheats = startOnCheats
        };
    }

    internal sealed class TapSequence
    {
        private int _count;
        private double _previous;

        internal void Reset() => _count = 0;

        internal bool Tap(double time, double interval)
        {
            if (time < _previous || time - _previous > interval)
                _count = 0;
            _previous = time;
            if (++_count < 3)
                return false;

            Reset();
            return true;
        }
    }
}
