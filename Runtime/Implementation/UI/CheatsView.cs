using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal sealed class CheatsView : VisualElement
    {
        private readonly ScrollView _scroll;
        private readonly List<CheatControl> _controls = new();
        private readonly HashSet<string> _folded = new();
        private readonly bool _editing;
        private int _revision = -1;
        private string _query = "";

        internal CheatsView(bool editing)
        {
            AddToClassList("ub-page");
            _editing = editing;
            if (editing)
                Ui.Text(this, "Edit Mode  /  Enter Play Mode for game actions.", "ub-hint");
            Ui.Search(this, "Search cheats or groups", query =>
            {
                _query = query;
                Build();
                _scroll.scrollOffset = Vector2.zero;
            });
            _scroll = new ScrollView(ScrollViewMode.Vertical).AddTo(this, "ub-scroll");
            Refresh();
            schedule.Execute(() => Refresh()).Every(250);
        }

        internal void CancelConfirmations()
        {
            foreach (var control in _controls)
                control.CancelConfirmation();
        }

        internal void Refresh(bool retry = false)
        {
            if (style.display == DisplayStyle.None)
                return;
            CheatCatalog.Prune();
            if (_revision != CheatCatalog.Revision)
            {
                Build();
                return;
            }

            foreach (var control in _controls)
                control.Refresh(retry);
        }

        private void Build()
        {
            _controls.Clear();
            _scroll.Clear();
            string group = null;
            VisualElement content = null;
            // Геттер первого контрола может зарегистрировать или удалить другие читы.
            var members = new List<CheatMember>(CheatCatalog.Members);
            _revision = CheatCatalog.Revision;
            foreach (var member in members)
            {
                if (!member.Available || !member.Matches(_query))
                    continue;
                if (group != member.group)
                {
                    group = member.group;
                    content = Group(group);
                }

                var control = new CheatControl(member, !_editing || member.options.EditMode);
                _controls.Add(control);
                content.Add(control);
            }
            if (_controls.Count == 0)
                Ui.Text(_scroll, _query == "" ? "No cheats yet. Add [Cheat] to a static method or property." :
                    "No matching cheats.", "ub-empty");
        }

        private VisualElement Group(string title)
        {
            var section = Ui.Box(_scroll, "ub-section");
            var header = new Button { enableRichText = false }.AddTo(section, "ub-group");
            var content = Ui.Box(section, "ub-group-content");
            bool collapsed = _query == "" && _folded.Contains(title);
            void Update()
            {
                if (collapsed)
                    CancelConfirmations();
                content.Show(!collapsed);
                header.text = (collapsed ? "+   " : "−   ") + title;
            }

            header.clicked += () =>
            {
                collapsed = !collapsed;
                if (collapsed)
                    _folded.Add(title);
                else
                    _folded.Remove(title);
                Update();
            };
            Update();
            return content;
        }
    }
}
