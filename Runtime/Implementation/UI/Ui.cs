using System;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal static class Ui
    {
        internal static T AddTo<T>(this T element, VisualElement parent, string style) where T : VisualElement
        {
            element.AddToClassList(style);
            parent.Add(element);
            return element;
        }

        internal static VisualElement Box(VisualElement parent, string style) =>
            new VisualElement().AddTo(parent, style);

        internal static Label Text(VisualElement parent, string value, string style) =>
            new Label(value) { enableRichText = false, pickingMode = PickingMode.Ignore }.AddTo(parent, style);

        internal static Button Button(VisualElement parent, string value, Action action, string style) =>
            new Button(action) { text = value, enableRichText = false }.AddTo(parent, style);

        internal static TextField Search(VisualElement parent, string hint, Action<string> change)
        {
            var row = Box(parent, "ub-search");
            var input = new TextField { maxLength = 200 }.AddTo(row, "ub-input");
            input.textEdition.placeholder = hint;
            input.RegisterValueChangedCallback(e => change(e.newValue.Trim()));
            var clear = Button(row, "Clear", () => input.value = "", "ub-clear");
            clear.visible = false;
            input.RegisterValueChangedCallback(e => clear.visible = e.newValue.Length > 0);
            return input;
        }

        internal static void Show(this VisualElement element, bool show) =>
            element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
