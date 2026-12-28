using UnityEngine;

namespace Unibugger
{
    // Координаты в пунктах UI Toolkit относительно безопасной области.
    internal sealed class FloatingMotion
    {
        private const float Friction = 7.5f;
        private const float MinLaunchSpeed = 180;
        private const float MaxLaunchSpeed = 3000;

        private readonly Vector2 _size;
        private readonly Vector2 _anchor;
        private readonly Vector2 _offset;
        private Vector2 _limit;
        private Vector2 _velocity;
        private bool _moved;

        internal Vector2 Position { get; private set; }
        internal Vector2 Size { get; private set; }
        internal Rect Bounds => new(Position, Size);
        internal bool Moving => _velocity.sqrMagnitude > 0;

        internal FloatingMotion(Vector2 size, Vector2 anchor, Vector2 offset)
        {
            _size = size;
            _anchor = anchor;
            _offset = offset;
        }

        internal void Resize(Vector2 area)
        {
            Stop();
            var relative = _anchor;
            if (_moved)
            {
                if (_limit.x > 0)
                    relative.x = Position.x / _limit.x;
                if (_limit.y > 0)
                    relative.y = Position.y / _limit.y;
            }

            // В узком окне оставляем место для второго элемента хотя бы вдоль длинной стороны.
            var available = area;
            if (area.x > area.y)
                available.x /= 3;
            else
                available.y /= 3;
            Size = _size * Mathf.Clamp01(Mathf.Min(available.x / _size.x, available.y / _size.y));
            _limit = Vector2.Max(area - Size, Vector2.zero);
            Position = Clamp(Vector2.Scale(_limit, relative) + (_moved ? Vector2.zero : _offset));
        }

        internal void Drag(Vector2 desired, float elapsed)
        {
            var next = Clamp(desired);
            float dt = Mathf.Max(elapsed, 1f / 120);
            var sample = Vector2.ClampMagnitude((next - Position) / dt, MaxLaunchSpeed);
            _velocity = Moving ? Vector2.Lerp(_velocity, sample, 1 - Mathf.Exp(-dt * 35)) : sample;
            Position = next;
            _moved = true;
        }

        internal void Release(float stillTime)
        {
            // После остановки пальца не подбрасываем кнопку скоростью предыдущего движения.
            if (stillTime > 0.08f || _velocity.sqrMagnitude < MinLaunchSpeed * MinLaunchSpeed)
                Stop();
        }

        internal void Stop() => _velocity = Vector2.zero;

        internal void Advance(float seconds)
        {
            // Точный интеграл экспоненциального торможения. Дальность одинакова на 30 и 120 Гц.
            float decay = Mathf.Exp(-Friction * seconds);
            var next = Position + _velocity * ((1 - decay) / Friction);
            _velocity *= decay;
            Position = Clamp(next);
            if (next.x != Position.x)
                _velocity.x = 0;
            if (next.y != Position.y)
                _velocity.y = 0;
            if (_velocity.sqrMagnitude < 25)
                Stop();
        }

        internal void Separate(Rect other)
        {
            if (!Bounds.Overlaps(other))
                return;

            // Выбираем ближайшую свободную сторону, чтобы обе кнопки можно было снова взять.
            var best = Position;
            float distance = float.PositiveInfinity;
            TryPlace(other.xMin - Size.x, Position.y);
            TryPlace(other.xMax, Position.y);
            TryPlace(Position.x, other.yMin - Size.y);
            TryPlace(Position.x, other.yMax);
            if (best.x != Position.x)
                _velocity.x = 0;
            if (best.y != Position.y)
                _velocity.y = 0;
            Position = best;

            void TryPlace(float x, float y)
            {
                if (x < 0 || y < 0 || x > _limit.x || y > _limit.y)
                    return;
                var candidate = new Vector2(x, y);
                float delta = (Position - candidate).sqrMagnitude;
                if (delta >= distance)
                    return;
                best = candidate;
                distance = delta;
            }
        }

        private Vector2 Clamp(Vector2 point) => Vector2.Min(Vector2.Max(point, Vector2.zero), _limit);
    }
}
