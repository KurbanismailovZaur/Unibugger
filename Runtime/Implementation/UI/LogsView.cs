using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Entry = Unibugger.LogBuffer.Entry;

namespace Unibugger
{
    internal sealed class LogsView : VisualElement
    {
        private readonly LogBuffer _buffer;
        private readonly List<Entry> _entries = new();
        private readonly List<Entry> _visible = new();
        private readonly ListView _list;
        private readonly Label _empty;
        private readonly Label _stack;
        private readonly VisualElement _detail;
        private readonly TextField _search;
        private readonly Button[] _filters = new Button[3];
        private readonly bool[] _enabled = { true, true, true };
        private readonly int[] _counts = new int[3];
        private long _version = -1;
        private string _query = "";

        internal LogsView(LogBuffer buffer)
        {
            _buffer = buffer;
            AddToClassList("ub-page");

            _search = Ui.Search(this, "Find message or stack trace", query =>
            {
                _query = query;
                Filter();
            });
            var toolbar = Ui.Box(this, "ub-row");
            for (int i = 0; i < _filters.Length; i++)
            {
                int index = i;
                _filters[i] = Ui.Button(toolbar, "", () =>
                {
                    _enabled[index] = !_enabled[index];
                    Filter();
                }, "ub-filter");
            }

            Ui.Button(toolbar, "Clear", () =>
            {
                _buffer.Clear();
                CloseDetail();
                Refresh();
            }, "ub-clear-logs");
            _empty = Ui.Text(this, "", "ub-empty");
            _list = new ListView(_visible, 48, MakeRow, BindRow)
            {
                selectionType = SelectionType.None,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight
            }.AddTo(this, "ub-list");

            _detail = Ui.Box(this, "ub-details");
            var actions = Ui.Box(_detail, "ub-row");
            Ui.Text(actions, "Log details", "ub-label");
            Ui.Button(actions, "Copy", () => GUIUtility.systemCopyBuffer = _stack.text, "ub-copy");
            Ui.Button(actions, "Back", CloseDetail, "ub-back");
            var scroll = new ScrollView().AddTo(_detail, "ub-scroll");
            _stack = Ui.Text(scroll, "", "ub-stack");
            CloseDetail();
            Refresh();
            schedule.Execute(Refresh).Every(200);
        }

        private static int Level(Entry entry) => entry.IsError ? 2 : entry.type == LogType.Warning ? 1 : 0;

        private VisualElement MakeRow()
        {
            var row = new Button { enableRichText = false };
            row.AddToClassList("ub-entry");
            row.AddToClassList("ub-log-entry");
            Ui.Text(row, "", "ub-time");
            Ui.Text(row, "", "ub-message");
            row.clicked += () => Details((Entry)row.userData);
            return row;
        }

        private void BindRow(VisualElement row, int index)
        {
            var item = _visible[index];
            row.userData = item;
            row.EnableInClassList("ub-error", item.IsError);
            row.EnableInClassList("ub-warn", item.type == LogType.Warning);
            ((Label)row[0]).text = $"{item.time:HH:mm:ss.fff}   {item.type}";
            var text = item.message;
            if (text.Length > 240)
                text = text.Substring(0, 240) + "…";
            ((Label)row[1]).text = text.Replace('\r', ' ').Replace('\n', ' ');
        }

        private void Details(Entry item)
        {
            _stack.text = item.ToString();
            _detail.Show(true);
            _detail.Q<ScrollView>().scrollOffset = Vector2.zero;
        }

        private void CloseDetail()
        {
            _detail.Show(false);
            _stack.text = "";
        }

        private void Filter()
        {
            _visible.Clear();
            Array.Clear(_counts, 0, _counts.Length);
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var item = _entries[i];
                if (!item.Matches(_query))
                    continue;

                int level = Level(item);
                _counts[level]++;
                if (_enabled[level])
                    _visible.Add(item);
            }

            _filters[0].text = $"Info {_counts[0]}";
            _filters[1].text = $"Warn {_counts[1]}";
            _filters[2].text = $"Error {_counts[2]}";
            for (int i = 0; i < _filters.Length; i++)
                _filters[i].EnableInClassList("ub-selected", _enabled[i]);
            _empty.Show(_visible.Count == 0);
            _list.Show(_visible.Count != 0);
            _empty.text = _entries.Count == 0 ? "Waiting for logs…" : "No matching logs.";
            _list.RefreshItems();
        }

        internal void Refresh()
        {
            if (style.display != DisplayStyle.None && _buffer.Read(_entries, ref _version))
                Filter();
        }

        internal void ShowError(Entry error)
        {
            CloseDetail();
            _query = "";
            _search.value = "";
            _enabled[2] = true;
            _buffer.Read(_entries, ref _version);
            Filter();
            Details(error);
        }
    }
}
