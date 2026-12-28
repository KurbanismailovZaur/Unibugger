using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal sealed class RemoteConfigsView : VisualElement, IDisposable
    {
        internal enum Layer { Effective, Local, Fetched, Overrides }

        private readonly IRemoteConfigs _source;
        private readonly List<RemoteConfigEntry> _visible = new();
        private readonly Button[] _filters = new Button[4];
        private readonly VisualElement _browser;
        private readonly ListView _list;
        private readonly Label _summary;
        private readonly Label _empty;
        private readonly Label _problem;
        private readonly RemoteConfigDetails _details;
        private Layer _layer;
        private string _query = "";
        private bool _disposed;

        internal RemoteConfigsView(IRemoteConfigs source, int rowHeight = 64)
        {
            _source = source;
            AddToClassList("ub-page");
            _problem = Ui.Text(this, "", "ub-problem");
            _browser = Ui.Box(this, "ub-page");
            var toolbar = Ui.Box(_browser, "ub-row");
            Ui.Search(toolbar, "Find configs", query =>
            {
                _query = query;
                Refresh(true);
            }).parent.AddToClassList("ub-config-search");
            Ui.Button(toolbar, "Manage", () => ShowDetails(null), "ub-manage");
            var layers = Ui.Box(_browser, "ub-row");
            for (int i = 0; i < _filters.Length; i++)
            {
                var layer = (Layer)i;
                _filters[i] = Ui.Button(layers, layer.ToString(), () =>
                {
                    _layer = layer;
                    Refresh(true);
                }, "ub-filter");
            }

            _summary = Ui.Text(_browser, "", "ub-summary");
            _empty = Ui.Text(_browser, "", "ub-empty");
            _list = new ListView(_visible, rowHeight, MakeRow, BindRow)
            {
                selectionType = SelectionType.None,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight
            }.AddTo(_browser, "ub-list");
            _details = new RemoteConfigDetails().AddTo(this, "ub-page");
            _details.Show(false);
            _details.back += OnDetailsBackEventHandler;
            _source.changed += OnSourceChangedEventHandler;
            Refresh(false);
        }

        private static string Preview(string value)
        {
            if (value.Length == 0)
                return "\"\"";
            if (value.Length > 240)
                value = value.Substring(0, 240) + "…";
            return value.Replace('\r', ' ').Replace('\n', ' ');
        }

        private static string Value(RemoteConfigEntry item, Layer layer) => layer switch
        {
            Layer.Local => item.Local,
            Layer.Fetched => item.Fetched,
            Layer.Overrides => item.Override,
            _ => item.Effective
        };

        internal static bool Matches(RemoteConfigEntry item, Layer layer, string query)
        {
            bool ContainsText(string text) => text?.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            string value = Value(item, layer);
            return value != null && (query.Length == 0 || ContainsText(item.Key) || ContainsText(item.Type) || ContainsText(value));
        }

        private VisualElement MakeRow()
        {
            var row = new Button { enableRichText = false };
            row.AddToClassList("ub-entry");
            Ui.Text(row, "", "ub-key");
            Ui.Text(row, "", "ub-message");
            row.clicked += () => ShowDetails((string)row.userData);
            return row;
        }

        private void BindRow(VisualElement row, int index)
        {
            var item = _visible[index];
            row.userData = item.Key;
            row.EnableInClassList("ub-overridden", item.Override != null);
            ((Label)row[0]).text = item.Key;
            string origin = item.Override != null ? "Override" : item.Fetched != null ? "Fetched" : "Local";
            string prefix = _layer == Layer.Effective ? $"{item.Type} · {origin}" : item.Type;
            ((Label)row[1]).text = $"{prefix}   {Preview(Value(item, _layer))}";
        }

        private void ShowDetails(string key)
        {
            _browser.Show(false);
            _details.Open(_source, key);
        }

        private void OnDetailsBackEventHandler()
        {
            _browser.Show(true);
            Refresh(false);
        }

        private void OnSourceChangedEventHandler() => Refresh(false);

        private void Refresh(bool resetScroll)
        {
            if (_disposed)
                return;
            _problem.Show(false);
            if (_browser.style.display == DisplayStyle.None)
            {
                _details.Refresh();
                return;
            }

            for (int i = 0; i < _filters.Length; i++)
                _filters[i].EnableInClassList("ub-selected", (int)_layer == i);
            _visible.Clear();
            try
            {
                var entries = _source.Entries;
                for (int i = 0; i < entries.Count; i++)
                {
                    var item = entries[i];
                    if (Matches(item, _layer, _query))
                        _visible.Add(item);
                }

                _empty.text = entries.Count == 0 ? "No remote configs yet." : "No matching configs.";
                string next = _source.LocalOnlyNextLaunch ? "Local only next launch" : _source.Status;
                _summary.text = $"{_visible.Count} of {entries.Count}   ·   {next}";
            }
            catch (Exception exception)
            {
                _problem.text = exception.GetBaseException().Message;
                _problem.Show(true);
                _visible.Clear();
                _summary.text = "";
            }

            _empty.Show(_visible.Count == 0);
            _list.Show(_visible.Count != 0);
            _list.RefreshItems();
            if (resetScroll && _visible.Count > 0)
                _list.ScrollToItem(0);
        }

        public void Dispose()
        {
            _disposed = true;
            _source.changed -= OnSourceChangedEventHandler;
            _details.Dispose();
        }
    }
}
