using System;
using UnityEngine.UIElements;
using ToolbarSearchField = UnityEditor.UIElements.ToolbarSearchField;

namespace Unibugger.Editor
{
    internal sealed class CheatFields : ICheatsEditor
    {
        public void AddSearch(VisualElement parent, bool editing, Action<string> search)
        {
            var input = new ToolbarSearchField().AddTo(parent, "ub-search-field");
            if (input.Q<TextField>() is { } text)
            {
                text.maxLength = 200;
                text.textEdition.placeholder = "Search cheats or groups";
            }
            input.RegisterValueChangedCallback(e => search(e.newValue?.Trim() ?? ""));
            if (editing)
                parent.Add(new HelpBox("Enter Play Mode for game actions.", HelpBoxMessageType.Info));
        }

        public VisualElement AddGroup(VisualElement parent, string title, bool expanded, Action<bool> toggle)
        {
            var group = new Foldout { text = title, value = expanded }.AddTo(parent, "ub-foldout");
            if (group.Q<Label>() is { } label)
            {
                label.enableRichText = false;
                label.style.whiteSpace = WhiteSpace.Normal;
                label.style.flexShrink = 1;
            }
            group.RegisterValueChangedCallback(e =>
            {
                // События вложенных переключателей также проходят через Foldout.
                if (e.target == group)
                    toggle(e.newValue);
            });
            return group.contentContainer;
        }

        public Action<object> AddField(VisualElement parent, CheatMember member, Action<object> change)
        {
            if (member.type == typeof(bool))
                return Bind(new Toggle(member.name));
            if (member.type.IsEnum)
                return Bind(new EnumField(member.name, (Enum)Enum.ToObject(member.type, 0)));
            if (member.type == typeof(string))
                return Bind(new TextField(member.name) { isDelayed = true });
            if (member.type == typeof(int))
                return Bind(new IntegerField(member.name) { isDelayed = true }, true);
            if (member.type == typeof(float))
                return Bind(new FloatField(member.name) { isDelayed = true }, true);
            return Bind(new DoubleField(member.name) { isDelayed = true }, true);

            Action<object> Bind<T>(BaseField<T> field, bool numeric = false)
            {
                field.AddToClassList(BaseField<T>.alignedFieldUssClassName);
                field.labelElement.enableRichText = false;
                field.labelElement.style.whiteSpace = WhiteSpace.Normal;
                field.AddTo(parent, numeric || member.type == typeof(string) ? "ub-input" : "ub-select");
                field.RegisterValueChangedCallback(e =>
                {
                    if (e.target != field)
                        return;
                    if (!numeric)
                    {
                        change(e.newValue);
                        return;
                    }

                    double value = Convert.ToDouble(e.newValue);
                    if (double.IsFinite(value))
                        change(member.Number(value));
                    else
                        field.SetValueWithoutNotify(e.previousValue);
                });
                return value => field.SetValueWithoutNotify((T)(value ?? ""));
            }
        }
    }
}
