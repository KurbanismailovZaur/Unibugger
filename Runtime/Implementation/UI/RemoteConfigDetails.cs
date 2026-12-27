using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal sealed class RemoteConfigDetails : VisualElement, IDisposable
    {
        private readonly Label _title;
        private readonly ScrollView _scroll;
        private readonly Label _problem;
        private readonly VisualElement _manage;
        private readonly Label _status;
        private readonly Button _local;
        private readonly VisualElement _confirm;
        private readonly Button _confirmButton;
        private readonly VisualElement _entry;
        private readonly Label _key;
        private readonly Label _values;
        private readonly TextField _input;
        private readonly Button _remove;

        private IRemoteConfigs _source;
        private string _selected;
        private Action _pending;
        private bool _editing;
        internal event Action back;

        internal RemoteConfigDetails()
        {
            var header = Ui.Box(this, "ub-row");
            _title = Ui.Text(header, "", "ub-label");
            Ui.Button(header, "Back", Close, "ub-back");
            _scroll = new ScrollView().AddTo(this, "ub-scroll");

            _manage = Ui.Box(_scroll, "ub-section");
            _status = Ui.Text(_manage, "", "ub-readonly");
            var row = Ui.Box(_manage, "ub-row");
            Ui.Text(row, "Local only next launch", "ub-label");
            _local = Ui.Button(row, "", () => Run(() =>
                _source.LocalOnlyNextLaunch = !_source.LocalOnlyNextLaunch), "ub-switch");
            Ui.Text(_manage, "On the next launch, clear the fetched cache and skip fetching for that session.", "ub-hint");
            Ui.Button(_manage, "Clear fetched cache", () => Confirm("Clear cache", () => _source.ClearCache()), "ub-action");
            Ui.Button(_manage, "Clear all overrides", () => Confirm("Clear overrides", () => _source.ClearOverrides()), "ub-action");
            _confirm = Ui.Box(_manage, "ub-row");
            Ui.Button(_confirm, "Cancel", Cancel, "ub-flex");
            _confirmButton = Ui.Button(_confirm, "", () =>
            {
                var action = _pending;
                Cancel();
                Run(action);
            }, "ub-danger");

            _entry = Ui.Box(_scroll, "ub-section");
            _key = Ui.Text(_entry, "", "ub-config-title");
            _values = Ui.Text(_entry, "", "ub-readonly");
            Ui.Text(_entry, "Override value", "ub-hint");
            _input = new TextField { multiline = true }.AddTo(_entry, "ub-input");
            _input.RegisterValueChangedCallback(_ => _editing = true);
            var actions = Ui.Box(_entry, "ub-row");
            _remove = Ui.Button(actions, "Remove override", () => Run(() =>
            {
                _source.ClearOverride(_selected);
                _editing = false;
            }), "ub-flex");
            Ui.Button(actions, "Apply", () => Run(Apply), "ub-flex");
            _problem = Ui.Text(_scroll, "", "ub-problem");
        }

        private static string Display(string value) => value switch { null => "—", "" => "\"\"", _ => value };

        private void Close()
        {
            Cancel();
            _source = null;
            this.Show(false);
            back?.Invoke();
        }

        private void Confirm(string text, Action action)
        {
            _confirmButton.text = text;
            _pending = action;
            _confirm.Show(true);
            _scroll.schedule.Execute(() => _scroll.ScrollTo(_confirm));
        }

        private void Cancel()
        {
            _pending = null;
            _confirm.Show(false);
        }

        private void Run(Action action)
        {
            if (_source == null || action == null)
                return;
            _problem.Show(false);
            try
            {
                action();
                Refresh();
            }
            catch (Exception exception) { Report(exception.GetBaseException().Message); }
        }

        private void Report(string error)
        {
            _problem.text = error;
            _problem.Show(true);
            _scroll.schedule.Execute(() => _scroll.ScrollTo(_problem));
        }

        private void Apply()
        {
            if (_source.TryOverride(_selected, _input.value, out string error))
                _editing = false;
            else
                Report(error ?? "Invalid value.");
        }

        private void RefreshEntry()
        {
            var entries = _source.Entries;
            for (int i = 0; i < entries.Count; i++)
            {
                var item = entries[i];
                if (item.Key != _selected)
                    continue;
                _key.text = $"{item.Key}  ·  {item.Type}";
                _values.text = $"Effective    {Display(item.Effective)}\nLocal    {Display(item.Local)}\n" +
                    $"Fetched    {Display(item.Fetched)}\nOverride    {Display(item.Override)}";
                _remove.SetEnabled(item.Override != null);
                if (!_editing)
                    _input.SetValueWithoutNotify(item.Effective ?? "");
                return;
            }
            Close();
        }

        internal void Refresh()
        {
            if (_source == null)
                return;
            try
            {
                if (_selected != null)
                {
                    RefreshEntry();
                    return;
                }
                bool enabled = _source.LocalOnlyNextLaunch;
                _local.text = enabled ? "On" : "Off";
                _local.EnableInClassList("ub-on", enabled);
                _status.text = _source.Status;
            }
            catch (Exception exception) { Report(exception.GetBaseException().Message); }
        }

        internal void Open(IRemoteConfigs source, string key)
        {
            _source = source;
            _selected = key;
            _editing = false;
            _title.text = key == null ? "Manage configs" : "Config details";
            _manage.Show(key == null);
            _entry.Show(key != null);
            _problem.Show(false);
            _scroll.scrollOffset = Vector2.zero;
            Cancel();
            this.Show(true);
            Refresh();
        }

        public void Dispose() => _source = null;
    }
}
