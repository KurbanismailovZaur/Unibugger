using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    // Окно редактора создаёт штатные поля Unity. Права, каталог и выполнение команд общие с игрой.
    internal interface ICheatsEditor
    {
        void AddSearch(VisualElement parent, bool editing, Action<string> search);
        VisualElement AddGroup(VisualElement parent, string title, bool expanded, Action<bool> toggle);
        Action<object> AddField(VisualElement parent, CheatMember member, Action<object> change);
    }

    internal sealed class CheatsView : VisualElement
    {
        private readonly ScrollView _scroll;
        private readonly List<CheatControl> _controls = new();
        private readonly HashSet<string> _folded = new();
        private readonly bool _editing;
        private readonly ICheatsEditor _editor;
        private int _revision = -1;
        private string _query = "";

        internal CheatsView(bool editing, ICheatsEditor editor = null)
        {
            AddToClassList("ub-page");
            _editing = editing;
            _editor = editor;
            if (editor == null)
                Ui.Search(this, "Search cheats or groups", Search);
            else
                editor.AddSearch(this, editing, Search);
            _scroll = new ScrollView(ScrollViewMode.Vertical).AddTo(this, "ub-scroll");
            Refresh();
            schedule.Execute(() => Refresh()).Every(250);
        }

        private void Search(string query)
        {
            if (_query == query)
                return;
            _query = query;
            Build();
            _scroll.scrollOffset = Vector2.zero;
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

                var control = new CheatControl(member, !_editing || member.options.EditMode, _editor);
                _controls.Add(control);
                content.Add(control);
            }
            if (_controls.Count == 0)
                Ui.Text(_scroll, _query == "" ? "No cheats yet. Add [Cheat] to a static method or property." :
                    "No matching cheats.", "ub-empty");
        }

        private VisualElement Group(string title)
        {
            bool expanded = _query != "" || !_folded.Contains(title);
            void Toggle(bool open)
            {
                if (open)
                    _folded.Remove(title);
                else
                {
                    _folded.Add(title);
                    CancelConfirmations();
                }
            }

            if (_editor != null)
                return _editor.AddGroup(_scroll, title, expanded, Toggle);

            var section = Ui.Box(_scroll, "ub-section");
            section.AddToClassList("ub-cheat-section");
            var header = new Button { enableRichText = false }.AddTo(section, "ub-group");
            var content = Ui.Box(section, "ub-group-content");
            void Update()
            {
                content.Show(expanded);
                header.text = (expanded ? "−   " : "+   ") + title;
            }
            header.clicked += () =>
            {
                expanded = !expanded;
                Toggle(expanded);
                Update();
            };
            Update();
            return content;
        }
    }
}
