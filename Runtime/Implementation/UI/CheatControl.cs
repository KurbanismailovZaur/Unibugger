using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger
{
    internal sealed class CheatControl : VisualElement
    {
        private readonly CheatMember _member;
        private readonly bool _allowed;
        private readonly Label _feedback;
        private Action<object> _display;
        private bool _failed;
        private VisualElement _confirmation;
        private object _lastValue;

        internal CheatControl(CheatMember member, bool allowed, ICheatsEditor editor = null)
        {
            _member = member;
            _allowed = allowed;
            AddToClassList("ub-control");
            name = member.name;
            if (member.issue != null)
            {
                Ui.Text(this, member.name + "  /  " + member.issue, "ub-problem");
                return;
            }

            if (member.IsAction)
                ActionButton();
            else
                Value(editor);
            _feedback = Ui.Text(this, "", "ub-problem");
            _feedback.Show(false);
            SetEnabled(allowed);
            Refresh();
        }

        internal void Refresh(bool retry = false)
        {
            if (retry && _failed)
            {
                _failed = false;
                _feedback.Show(false);
                _lastValue = null;
            }
            if (!_allowed || _display == null || _failed || !_member.Available)
                return;
            var focus = panel?.focusController?.focusedElement as VisualElement;
            if (focus != null && Contains(focus))
                for (var element = focus; element != null && element != this; element = element.parent)
                    if (element.ClassListContains("ub-input"))
                        return;

            try
            {
                var value = _member.Read();
                if (Equals(_lastValue, value) && _lastValue != null)
                    return;
                _display(value);
                _lastValue = value;
            }
            catch (Exception exception) { Report(exception); }
        }

        private void Report(Exception exception)
        {
            _failed = true;
            _feedback.text = exception.GetBaseException().Message;
            _feedback.Show(true);
            Debug.LogException(exception.GetBaseException());
        }

        private void Invoke(object value = null)
        {
            if (!_allowed || !_member.Available)
                return;
            try
            {
                _failed = false;
                _feedback.Show(false);
                _member.Apply(value);
                if (!_member.IsAction && _member.Available)
                {
                    _lastValue = _member.Read();
                    _display(_lastValue);
                }
            }
            catch (Exception exception) { Report(exception); }
        }

        internal void CancelConfirmation() => _confirmation?.Show(false);

        private void ActionButton()
        {
            var action = new Button { text = _member.name, enableRichText = false }.AddTo(this, "ub-action");
            if (!_member.options.Confirm)
            {
                action.clicked += () => Invoke();
                return;
            }

            _confirmation = Ui.Box(this, "ub-row");
            CancelConfirmation();
            action.clicked += () => _confirmation.Show(_confirmation.style.display == DisplayStyle.None);
            Ui.Button(_confirmation, "Cancel", CancelConfirmation, "ub-flex");
            Ui.Button(_confirmation, "Confirm", () =>
            {
                CancelConfirmation();
                Invoke();
            }, "ub-danger");
        }

        private void Toggle()
        {
            if (!_allowed || !_member.Available)
                return;
            try { Invoke(!(bool)_member.Read()); }
            catch (Exception exception) { Report(exception); }
        }

        private void Value(ICheatsEditor editor)
        {
            if (editor != null && !_member.readOnly)
            {
                if (_member.type == typeof(int) || _member.type == typeof(float) || _member.type == typeof(double))
                    Number(editor);
                else
                    _display = editor.AddField(this, _member, Invoke);
                return;
            }

            var header = Ui.Box(this, "ub-row");
            Ui.Text(header, _member.name, "ub-label");
            if (_member.readOnly)
            {
                var value = Ui.Text(this, "", "ub-readonly");
                _display = v => value.text = v?.ToString() ?? "—";
            }
            else if (_member.type == typeof(bool))
            {
                var button = Ui.Button(header, "Off", Toggle, "ub-switch");
                _display = v =>
                {
                    bool on = (bool)v;
                    button.text = on ? "On" : "Off";
                    button.EnableInClassList("ub-on", on);
                };
            }
            else if (_member.type.IsEnum)
            {
                var field = new DropdownField().AddTo(this, "ub-select");
                field.choices.AddRange(Enum.GetNames(_member.type));
                field.RegisterValueChangedCallback(e => Invoke(Enum.Parse(_member.type, e.newValue)));
                _display = v => field.SetValueWithoutNotify(v.ToString());
            }
            else if (_member.type == typeof(string))
            {
                var field = new TextField { isDelayed = true }.AddTo(this, "ub-input");
                field.RegisterValueChangedCallback(e => Invoke(e.newValue));
                _display = v => field.SetValueWithoutNotify((string)v ?? "");
            }
            else
                Number(null);
        }

        private void Number(ICheatsEditor editor)
        {
            var options = _member.options;
            var row = Ui.Box(this, "ub-row");
            double current = 0;
            void Set(double value)
            {
                if (double.IsFinite(value))
                    Invoke(_member.Number(value));
            }

            void Step(double delta)
            {
                if (!_allowed || !_member.Available)
                    return;
                try { Set(Convert.ToDouble(_member.Read()) + delta); }
                catch (Exception exception) { Report(exception); }
            }

            var display = editor?.AddField(row, _member, Invoke);
            Ui.Button(row, "−", () => Step(-options.Step), "ub-step");
            if (editor == null)
            {
                var field = new TextField { isDelayed = true, maxLength = 32 }.AddTo(row, "ub-input");
                field.textEdition.keyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
                field.RegisterValueChangedCallback(e =>
                {
                    var raw = e.newValue.Trim().Replace(',', '.');
                    if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                        && double.IsFinite(value))
                        Set(value);
                    else
                        field.SetValueWithoutNotify(current.ToString("R", CultureInfo.InvariantCulture));
                });
                display = value => field.SetValueWithoutNotify(Convert.ToString(value, CultureInfo.InvariantCulture));
            }
            Ui.Button(row, "+", () => Step(options.Step), "ub-step");

            Slider slider = null;
            if (_member.Ranged && options.Min >= -float.MaxValue && options.Max <= float.MaxValue &&
                (float)options.Min < (float)options.Max)
            {
                slider = new Slider((float)options.Min, (float)options.Max).AddTo(this, "ub-slider");
                slider.RegisterValueChangedCallback(e =>
                {
                    double ticks = Math.Round((e.newValue - options.Min) / options.Step);
                    Set(e.newValue >= slider.highValue ? options.Max : options.Min + ticks * options.Step);
                });
            }

            _display = v =>
            {
                current = Convert.ToDouble(v);
                display(v);
                if (double.IsFinite(current))
                    slider?.SetValueWithoutNotify((float)current);
            };
        }
    }
}
