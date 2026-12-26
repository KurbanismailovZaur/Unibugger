using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unibugger
{
    // Обработчик Unity может вызываться одновременно с нескольких потоков.
    internal sealed class LogBuffer
    {
        internal readonly struct Entry
        {
            internal readonly DateTime time;
            internal readonly LogType type;
            internal readonly string message;
            internal readonly string stack;

            internal bool IsError => type is LogType.Exception or LogType.Error or LogType.Assert;

            internal Entry(LogType type, string message, string stack)
            {
                this.type = type;
                time = DateTime.Now;
                this.message = Limit(message, 8192);
                this.stack = Limit(stack, 16384);
            }

            private static string Limit(string text, int length) =>
                text == null ? "" : text.Length > length ? text.Substring(0, length) + "…" : text;

            internal bool Matches(string query) =>
                string.IsNullOrEmpty(query) || message.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                stack.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

            public override string ToString() => $"[{time:HH:mm:ss.fff}] {type}\n{message}\n{stack}";
        }

        private readonly object _gate = new();
        private readonly Queue<Entry> _entries = new();
        private int _capacity;
        private long _version;
        private int _unread;
        // Поток сообщений может вытеснить ошибку до того, как игрок откроет уведомление.
        private Entry? _latestError;

        internal int Unread
        {
            get { lock (_gate) return _unread; }
        }

        internal LogBuffer(int capacity) => SetCapacity(capacity);

        internal void SetCapacity(int capacity)
        {
            lock (_gate)
            {
                _capacity = Math.Max(1, capacity);
                while (_entries.Count > _capacity)
                    _entries.Dequeue();
                _version++;
            }
        }

        internal void Add(string message, string stack, LogType type)
        {
            lock (_gate)
            {
                var entry = new Entry(type, message, stack);
                _version++;
                if (_entries.Count == _capacity)
                    _entries.Dequeue();
                _entries.Enqueue(entry);
                if (entry.IsError)
                {
                    _latestError = entry;
                    if (_unread < int.MaxValue)
                        _unread++;
                }
            }
        }

        internal bool Read(List<Entry> destination, ref long version)
        {
            lock (_gate)
            {
                if (version == _version)
                    return false;
                destination.Clear();
                foreach (var item in _entries)
                    destination.Add(item);
                version = _version;
                return true;
            }
        }

        internal Entry? Acknowledge()
        {
            lock (_gate)
            {
                var latest = _latestError;
                _unread = 0;
                _latestError = null;
                return latest;
            }
        }

        internal void Clear()
        {
            lock (_gate)
            {
                _entries.Clear();
                _unread = 0;
                _latestError = null;
                _version++;
            }
        }
    }
}
