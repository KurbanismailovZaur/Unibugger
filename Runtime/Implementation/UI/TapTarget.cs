using System;
using UnityEngine;

namespace Unibugger
{
    internal sealed class TapTarget : FloatingControl
    {
        private const float IdleDelay = 1.5f;
        private readonly Action _open;
        private bool _openOnTap;
        private float _idleTime;

        internal TapTarget(PanelOptions options, Action open)
            : base(Vector2.one * options.size, Anchor(options.position), (Vector2.one - 2 * Anchor(options.position)) * 8)
        {
            _open = open;
            name = "UnibuggerTapTarget";
            AddToClassList("ub-launcher");
        }

        private static Vector2 Anchor(TapPosition position) => position switch
        {
            TapPosition.TopCenter => new Vector2(0.5f, 0),
            TapPosition.TopRight => Vector2.right,
            TapPosition.MiddleLeft => new Vector2(0, 0.5f),
            TapPosition.MiddleRight => new Vector2(1, 0.5f),
            TapPosition.BottomLeft => Vector2.up,
            TapPosition.BottomCenter => new Vector2(0.5f, 1),
            TapPosition.BottomRight => Vector2.one,
            _ => Vector2.zero
        };

        internal override void Advance(float seconds)
        {
            base.Advance(seconds);
            if (Active || _idleTime >= IdleDelay)
                return;
            _idleTime += seconds;
            if (_idleTime >= IdleDelay)
                AddToClassList("ub-idle");
        }

        internal override void OnPress(bool moving)
        {
            // Первое касание тусклой или летящей кнопки только подсвечивает и останавливает её.
            bool bright = !ClassListContains("ub-idle") || panel != null && Mathf.Approximately(resolvedStyle.opacity, 1);
            _openOnTap = !moving && bright;
            _idleTime = 0;
            RemoveFromClassList("ub-idle");
        }

        internal override void OnTap()
        {
            if (!_openOnTap)
                return;
            _openOnTap = false;
            _open();
        }

        internal override void OnInterrupted() => _openOnTap = false;
    }
}
