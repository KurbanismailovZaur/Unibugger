using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Scripting;

[assembly: InternalsVisibleTo("Unibugger.Runtime")]
[assembly: InternalsVisibleTo("Unibugger.Editor.Tests")]

namespace Unibugger
{
    /// <summary>Показывает метод, свойство или поле в общей панели читов.</summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, Inherited = false)]
    [RequireAttributeUsages]
    public sealed class CheatAttribute : Attribute
    {
        public string Name { get; }
        public string Group { get; set; } = "General";
        /// <summary>Порядок всей группы. Достаточно указать на одном чите. Ноль оставляет порядок по умолчанию.</summary>
        public int GroupOrder { get; set; }
        public int Order { get; set; }
        public double Min { get; set; } = double.NegativeInfinity;
        public double Max { get; set; } = double.PositiveInfinity;
        public double Step { get; set; } = 1;
        public bool Confirm { get; set; }
        public bool EditMode { get; set; }

        public CheatAttribute(string name = null) => Name = name;
    }

    /// <summary>Вызывайте из главного потока. Без сборки Unibugger.Runtime вызовы безопасны.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class DebugPanel
    {
        internal static Action<object> register;
        internal static Action<object> unregister;
        internal static Action<bool> open;
        internal static Action openRemoteConfigs;
        internal static Action close;
        internal static Func<Vector2, bool> hitTest;
        internal static int closedFrame = -1;

        internal static IRemoteConfigs RemoteConfigs { get; private set; }
        internal static event Action remoteConfigsChanged;

        public static bool IsEnabled => register != null;
        public static bool IsOpen { get; internal set; }

        /// <summary>Учитывает кадр закрытия, чтобы одно нажатие не дошло до игры.</summary>
        public static bool BlocksInput => IsOpen || (IsEnabled && Time.frameCount == closedFrame);

        /// <summary>Точка в пикселях экрана с началом координат слева внизу.</summary>
        public static bool BlocksPointer(Vector2 screenPosition) =>
            BlocksInput || hitTest?.Invoke(screenPosition) == true;

        internal static void Reset()
        {
            register = unregister = null;
            open = null;
            openRemoteConfigs = null;
            RemoteConfigs = null;
            remoteConfigsChanged = null;
            close = null;
            hitTest = null;
            closedFrame = -1;
            IsOpen = false;
        }

        public static void OpenLogs() => open?.Invoke(false);
        public static void OpenCheats() => open?.Invoke(true);
        public static void OpenRemoteConfigs()
        {
            if (RemoteConfigs != null)
                openRemoteConfigs?.Invoke();
        }

        public static void Close() => close?.Invoke();

        /// <summary>Показывает вкладку Remote Configs. Повторный вызов с другим объектом заменяет источник.</summary>
        public static void RegisterRemoteConfigs(IRemoteConfigs source)
        {
            if (!IsEnabled || source == null || ReferenceEquals(source, RemoteConfigs))
                return;
            RemoteConfigs = source;
            remoteConfigsChanged?.Invoke();
        }

        /// <summary>Скрывает вкладку только при снятии с регистрации текущего источника.</summary>
        public static void UnregisterRemoteConfigs(IRemoteConfigs source)
        {
            if (source == null || !ReferenceEquals(source, RemoteConfigs))
                return;
            RemoteConfigs = null;
            remoteConfigsChanged?.Invoke();
        }

        /// <summary>Регистрирует отмеченные члены конкретного экземпляра до Unregister.</summary>
        public static void Register(object target) => register?.Invoke(target);
        public static void Unregister(object target) => unregister?.Invoke(target);
    }
}
