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
        public int capacity = 500;
        public bool showErrors = true;
        public bool showFps;
        public bool startOnCheats;

        internal PanelOptions Snapshot() => new()
        {
            position = Enum.IsDefined(typeof(TapPosition), position) ? position : TapPosition.TopLeft,
            size = Mathf.Clamp(size, 32, 120),
            capacity = Mathf.Clamp(capacity, 20, 5000),
            showErrors = showErrors,
            showFps = showFps,
            startOnCheats = startOnCheats
        };
    }
}
