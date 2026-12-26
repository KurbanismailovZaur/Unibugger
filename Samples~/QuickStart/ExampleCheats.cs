using UnityEngine;

namespace Unibugger.Samples
{
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    internal static partial class ExampleCheats
    {
        private enum Weather { Clear, Rain, Snow }

        [Cheat("Coins", Group = "Inventory", Min = 0, Max = 1000, Step = 10)]
        private static int Coins { get; set; } = 100;

        [Cheat("Add 50 coins", Group = "Inventory", Order = 1)]
        private static void AddCoins()
        {
            Coins = Mathf.Min(1000, Coins + 50);
            Debug.Log($"Coins: {Coins}");
        }

        [Cheat("Invincible", Group = "Player")]
        private static bool Invincible { get; set; }

        [Cheat("Player name", Group = "Player", Order = 1)]
        private static string PlayerName { get; set; } = "Alex";

        [Cheat("Weather", Group = "World")]
        private static Weather Current { get; set; }

        [Cheat("Time scale", Group = "World", Order = 1, Min = 0, Max = 2, Step = 0.1)]
        private static float Scale
        {
            get => Time.timeScale;
            set => Time.timeScale = value;
        }

        [Cheat("Normal speed", Group = "World", Order = 2)]
        private static void Resume() => Scale = 1;

        [Cheat("Report sample error", Group = "World", Order = 3, Confirm = true)]
        private static void ReportError() => Debug.LogError("Unibugger sample error");
    }
}
