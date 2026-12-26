using System;
using System.Reflection;

namespace Unibugger
{
    internal sealed class CheatMember
    {
        private readonly MemberInfo _member;
        internal object Target { get; private set; }
        private bool _detached;
        internal readonly CheatAttribute options;
        internal readonly string name;
        internal readonly string group;
        internal readonly Type type;
        internal readonly bool readOnly;
        internal readonly string issue;

        internal bool IsAction => _member is MethodInfo;
        internal bool Available => !_detached && (Target is not UnityEngine.Object obj || obj != null);
        internal bool Ranged => !double.IsInfinity(options.Min) && !double.IsInfinity(options.Max);

        internal CheatMember(object target, MemberInfo member, CheatAttribute options)
        {
            Target = target;
            this.options = options;
            _member = member;
            name = string.IsNullOrWhiteSpace(options.Name) ? member.Name : options.Name;
            group = string.IsNullOrWhiteSpace(options.Group) ? "General" : options.Group;
            switch (member)
            {
                case FieldInfo field:
                    type = field.FieldType;
                    readOnly = field.IsInitOnly || field.IsLiteral;
                    break;
                case PropertyInfo property when property.CanRead && property.GetIndexParameters().Length == 0:
                    type = property.PropertyType;
                    readOnly = !property.CanWrite;
                    break;
                case MethodInfo method when !method.IsGenericMethod && method.ReturnType == typeof(void)
                                            && method.GetParameters().Length == 0:
                    return;
                default:
                    issue = "Expected a readable field, property or void method without arguments.";
                    return;
            }

            if (type == typeof(bool) || type == typeof(string) || type.IsEnum)
                return;
            if (type != typeof(int) && type != typeof(float) && type != typeof(double))
                issue = $"Unsupported type: {type.Name}";
            else if (!double.IsFinite(options.Step) || options.Step <= 0 ||
                     !(options.Min < options.Max) || (type == typeof(int) &&
                     (options.Step % 1 != 0 || Math.Ceiling(options.Min) > Math.Floor(options.Max)
                      || options.Min > int.MaxValue || options.Max < int.MinValue)))
                issue = "Check Min, Max and Step.";
        }

        internal bool Matches(string query) => string.IsNullOrEmpty(query) ||
            name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
            group.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

        // Скрытая вкладка может хранить контрол до следующей перерисовки.
        internal void Detach()
        {
            _detached = true;
            Target = null;
        }

        internal object Read() => _member switch
        {
            PropertyInfo property => property.GetValue(Target),
            FieldInfo field => field.GetValue(Target),
            _ => null
        };

        internal object Number(double value)
        {
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(nameof(value));
            if (type == typeof(int))
                return (int)Math.Clamp(Math.Round(value), Math.Max(int.MinValue, Math.Ceiling(options.Min)),
                    Math.Min(int.MaxValue, Math.Floor(options.Max)));
            value = Math.Clamp(value, options.Min, options.Max);
            if (type == typeof(float))
                return (float)Math.Clamp(value, -float.MaxValue, float.MaxValue);
            return value;
        }

        internal void Apply(object value = null)
        {
            if (!Available || readOnly || issue != null)
                return;

            switch (_member)
            {
                case MethodInfo method:
                    method.Invoke(Target, null);
                    break;
                case FieldInfo field:
                    field.SetValue(Target, value);
                    break;
                case PropertyInfo property:
                    property.SetValue(Target, value);
                    break;
            }
        }
    }
}
