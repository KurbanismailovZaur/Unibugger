# Unibugger

Monitor FPS, read Unity logs and change game values on a phone. Tap the bright bug icon once to open the full-screen panel. If the icon has faded, tap to wake it, then tap again to open. Run the same cheats in a native Unity Editor window during Play Mode.

[Documentation in Notion](https://app.notion.com/p/mashabela/Unibugger-441b35befbee801b93d7f17d05608ce9) · [English guide](Documentation~/Guide.en.md) · [Руководство на русском](Documentation~/Guide.ru.md) · [OpenUPM](https://openupm.com/packages/com.codomaster.unibugger/)

<p>
  <img src="Documentation~/Images/Logs.png" alt="Filter messages by severity or search the stack trace" width="245">
  <img src="Documentation~/Images/Cheats.png" alt="Change inventory, player options and world settings" width="245">
  <img src="Documentation~/Images/RemoteConfigs.png" alt="Compare local and fetched values and try an override" width="245">
</p>

## Install Unibugger 1.4.0

Requires **Unity 6.7 (6000.7.0f1) or later**. Choose one installation method.

- **Git** — In Package Manager, select **Install package from git URL** and paste `https://github.com/KurbanismailovZaur/Unibugger.git#v1.4.0`.
- **OpenUPM** — Add `com.codomaster.unibugger` to the OpenUPM scopes and install the package by name. With the CLI, run `openupm add com.codomaster.unibugger@1.4.0`.

Unity installs the UI Toolkit module and Mono.Cecil. If you use assembly definitions, reference `Unibugger`. No scene changes are required.

Unity may show **Missing Signature** for the unsigned OpenUPM archive. Check the registry, package name and version against the [package manifest](package.json).

## Try it

Save this example as `Assets/GameCheats.cs`.

```csharp
using Unibugger;
using UnityEngine;

public static class GameCheats
{
    [Cheat("Time scale", Group = "Game", Min = 0, Max = 2, Step = 0.1)]
    public static float Speed
    {
        get => Time.timeScale;
        set => Time.timeScale = value;
    }

    [Cheat("Normal speed", Group = "Game", Order = 1)]
    public static void Resume() => Speed = 1;
}
```

1. Enter Play Mode. Tap the bright bug icon at the top left and open **Cheats**. If the icon is dim, wake it with a tap first.
2. Drag **Time scale** to zero.
3. Choose **Window → Unibugger → Cheats**. Press **Normal speed** and watch the slider return to one.

To try the same controls without writing code, import **Quick Start** from the Samples tab in Package Manager. Look for **Time scale** and **Normal speed** under **World**. In Play Mode, click **Add 50 coins** in the Editor and check that **Coins** changes from 100 to 150 in the Game view.

## Floating controls

Drag the bug icon or FPS counter away from a game button. Flick to glide and touch to stop. Both stay inside the safe area, including after rotation. Their positions last for the current session. After 1.5 seconds at rest, the bug icon fades to 25% opacity.

<img src="Documentation~/Images/Floating.png" alt="Bug icon while held" width="350"> <img src="Documentation~/Images/FloatingIdle.png" alt="Bug icon at rest with the FPS badge still visible" width="350">

Both controls receive pointer input. Games that read raw input should check `DebugPanel.BlocksPointer(screenPosition)` before starting a gesture. The [input guide](Documentation~/Guide.en.md#integrate-input) covers screen coordinates and panel state.

## Monitor FPS

Tap **FPS Off** next to **Close** on any in-game tab. The button shows the current frame rate. Close the panel to keep the reading over the game. To hide it, reopen the panel and tap the reading. This only changes the current session.

To start with the counter visible, select **Window → Unibugger → Settings → Performance → Show FPS on Start**. It defaults to off and only applies where Unibugger is enabled.

## Controls

Mark a static field, property or parameterless `void` method with `[Cheat]`. For instance members, call `DebugPanel.Register(this)` in `OnEnable` and `DebugPanel.Unregister(this)` in `OnDisable`.

| Member | Control |
| --- | --- |
| `void` method | Action button with optional `Confirm = true` |
| `bool` | On/off switch |
| `int`, `float`, `double` | Numeric input and step buttons, plus a slider with `Min` and `Max` |
| `enum` | Dropdown |
| `string` | Editable text |
| Read-only value | Live readout |

Use `Group` to collect controls under a collapsible heading. Set `GroupOrder` once per group to arrange the headings and `Order` on each member to sort its controls. **Window → Unibugger → Cheats** uses the Unity Editor theme and standard fields.

<img src="Documentation~/Images/EditorCheats.png" alt="Groups and native controls in the Unity Editor Cheats window" width="416">

**Logs** shows the severity, time to the millisecond and up to two lines of each message. Tap a row or an error alert to open the message and available stack trace. Search and filter records, copy details or clear the local history. Unibugger sends no logs over the network.

## Remote Configs

Call `DebugPanel.RegisterRemoteConfigs(source)` with an [IRemoteConfigs](Runtime/IRemoteConfigs.cs) implementation. The **Remote Configs** tab appears on the device and in **Window → Unibugger → Cheats** in Play Mode. Search effective, local, fetched and overridden values. Tap a key to edit it or **Manage** to clear the cache and request a local-only next launch. Call `DebugPanel.UnregisterRemoteConfigs(source)` when the source goes out of scope. See the [integration guide](Documentation~/Guide.en.md#remote-configs).

With [Unifetch](https://github.com/KurbanismailovZaur/Unifetch), reference `Unifetch.Unibugger`, call `configs.RegisterWithUnibugger()` and dispose the returned handle when the client shuts down.

## Build settings

Choose **Window → Unibugger → Settings** to set the initial icon position and size, select the initial tab and configure alerts. Share `ProjectSettings/Unibugger.asset` with your team.

| Context | Default |
| --- | --- |
| Play Mode | Enabled |
| Development Build | Enabled |
| Release Build | Disabled |

The two build switches are independent. `UNIBUGGER_FORCE` in Scripting Define Symbols overrides both. **Remove that symbol and turn off Release Build before distributing your game.** Anyone with access to an enabled build can open the panel. Disabled builds exclude the runtime panel assembly and host. The public API and your own game code can remain.

<img src="Documentation~/Images/Settings.png" alt="Unity Editor settings for the bug icon, FPS, alerts and build selection" width="400">

[MIT license](LICENSE.md) · [Changelog](CHANGELOG.md)
