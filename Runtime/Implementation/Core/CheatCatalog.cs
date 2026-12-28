using System;
using System.Collections.Generic;
using System.Reflection;

namespace Unibugger
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class CheatCatalog
    {
        private static readonly List<CheatMember> _members = new();
        private static readonly List<object> _instances = new();
        private static bool _scanned;
        internal static int Revision { get; private set; }

        internal static IReadOnlyList<CheatMember> Members
        {
            get
            {
                if (!_scanned)
                {
                    _scanned = true;
                    Discover();
                    Sort();
                }

                return _members;
            }
        }

        private static void Discover()
        {
            // Отражение откладывается до первого открытия Cheats и ограничено сборками клиентов.
            var api = typeof(CheatAttribute).Assembly.GetName().Name;
            foreach (var assembly in UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies())
            {
                if (assembly.IsDynamic || !Array.Exists(assembly.GetReferencedAssemblies(), a => a.Name == api))
                    continue;

                Type[] types;
                try { types = assembly.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types; }

                foreach (var type in types)
                    if (type != null && !type.ContainsGenericParameters)
                        Add(type, null, BindingFlags.Static);
            }
        }

        private static void Add(Type type, object target, BindingFlags scope)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var member in type.GetMembers(scope | flags))
            {
                if (member is not (FieldInfo or PropertyInfo or MethodInfo))
                    continue;
                var attribute = member.GetCustomAttribute<CheatAttribute>(false);
                if (attribute != null)
                    _members.Add(new CheatMember(target, member, attribute));
            }
        }

        private static void Sort()
        {
            // Участники одной группы могут принадлежать разным объектам и регистрироваться в любом порядке.
            var priorities = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var member in _members)
            {
                int hint = member.options.GroupOrder;
                if (hint != 0 && (!priorities.TryGetValue(member.group, out var current) || hint < current))
                    priorities[member.group] = hint;
            }

            _members.Sort((left, right) =>
            {
                priorities.TryGetValue(left.group, out int leftOrder);
                priorities.TryGetValue(right.group, out int rightOrder);
                if (leftOrder != rightOrder)
                    return leftOrder.CompareTo(rightOrder);
                var group = string.CompareOrdinal(left.group, right.group);
                if (group != 0)
                    return group;
                var order = left.options.Order.CompareTo(right.options.Order);
                return order != 0 ? order : string.CompareOrdinal(left.name, right.name);
            });
            Revision++;
        }

        internal static void Register(object target)
        {
            if (target == null || target is UnityEngine.Object obj && obj == null)
                throw new ArgumentNullException(nameof(target));
            if (target.GetType().IsValueType)
                throw new ArgumentException("Register a reference type.", nameof(target));
            if (_instances.Exists(existing => ReferenceEquals(existing, target)))
                return;

            _instances.Add(target);
            for (var type = target.GetType(); type != null && type != typeof(object); type = type.BaseType)
                Add(type, target, BindingFlags.Instance);
            Sort();
        }

        internal static void Unregister(object target)
        {
            if (target == null)
                return;
            _instances.RemoveAll(existing => ReferenceEquals(existing, target));
            RemoveUnavailable(target);
        }

        internal static void Prune()
        {
            _instances.RemoveAll(target => target is UnityEngine.Object obj && obj == null);
            RemoveUnavailable(null);
        }

        private static void RemoveUnavailable(object target)
        {
            int count = _members.Count;
            for (int i = _members.Count - 1; i >= 0; i--)
            {
                var member = _members[i];
                if (member.Available && (target == null || !ReferenceEquals(member.Target, target)))
                    continue;
                member.Detach();
                _members.RemoveAt(i);
            }
            if (count != _members.Count)
                Sort();
        }

        internal static void Reset()
        {
            foreach (var member in _members)
                member.Detach();
            _members.Clear();
            _instances.Clear();
            _scanned = false;
            Revision++;
        }
    }
}
