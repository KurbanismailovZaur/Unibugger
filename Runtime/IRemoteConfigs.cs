using System;
using System.Collections.Generic;

namespace Unibugger
{
    /// <summary>Состояние одного ключа. Для отсутствующего слоя передайте null, для пустого значения — "".</summary>
    public readonly struct RemoteConfigEntry
    {
        public string Key { get; }
        public string Type { get; }
        public string Local { get; }
        public string Fetched { get; }
        public string Override { get; }
        public string Effective { get; }

        public RemoteConfigEntry(string key, string type, string local, string fetched, string @override, string effective)
        {
            Key = key;
            Type = type;
            Local = local;
            Fetched = fetched;
            Override = @override;
            Effective = effective;
        }
    }

    /// <summary>Источник данных и действий вкладки Remote Configs. Все обращения происходят в главном потоке.</summary>
    public interface IRemoteConfigs
    {
        /// <summary>Одна запись на ключ, включая ключи, которые есть только на сервере.</summary>
        IReadOnlyList<RemoteConfigEntry> Entries { get; }
        /// <summary>Источник сохраняет флаг, при следующем запуске удаляет кеш и пропускает загрузку один раз.</summary>
        bool LocalOnlyNextLaunch { get; set; }
        string Status { get; }
        /// <summary>Вызовите после изменения данных, статуса или режима запуска.</summary>
        event Action changed;

        /// <summary>Проверьте тип значения. В случае ошибки сохраните прежнее значение и верните причину.</summary>
        bool TryOverride(string key, string value, out string error);
        void ClearOverride(string key);
        void ClearOverrides();
        void ClearCache();
    }
}
