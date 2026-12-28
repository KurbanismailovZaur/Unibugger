# Unibugger 1.4.0

[Русский](Guide.ru.md) · [Notion](https://app.notion.com/p/mashabela/Unibugger-441b35befbee801b93d7f17d05608ce9)

Use Unibugger to monitor FPS, read device logs in **Logs** and change the running game in **Cheats**. The **Remote Configs** tab appears when you register a source. The Editor window uses the same values and actions.

[GitHub](https://github.com/KurbanismailovZaur/Unibugger) · [OpenUPM](https://openupm.com/packages/com.codomaster.unibugger/)

## Quick start

1. Install the package in Unity 6.7 (6000.7.0f1) or later. For a Git installation open Window → Package Management → Package Manager, select Install package from git URL and paste `https://github.com/KurbanismailovZaur/Unibugger.git#v1.4.0`.
2. Save this example as `Assets/GameCheats.cs`. If your code uses an assembly definition, add a reference to `Unibugger`.
3. Enter Play Mode. Tap the bright bug icon at the top left. If it has faded, tap to wake it first. Select **Cheats** and set **Time scale** to 0.
4. Choose Window → Unibugger → Cheats and click **Normal speed**. The running game resumes at 1. Both panels reflect the change.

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

To try the same controls without writing code, import **Quick Start** from the Samples tab in Package Manager. Look for **Time scale** and **Normal speed** under **World**. In Play Mode, click **Add 50 coins** in the Editor and check that **Coins** changes from 100 to 150 in the Game view.

## Install with OpenUPM

If you installed the package via Git, remove that dependency before switching to the registry.

1. Open Edit → Project Settings → Package Manager → Scoped Registries.
2. Add **OpenUPM**, set URL to `https://package.openupm.com` and add the scope `com.codomaster.unibugger`. If that registry already exists, extend its scopes.
3. In Package Manager select Install package by name. Enter `com.codomaster.unibugger` and `1.4.0`.

With the OpenUPM CLI, run this from your project directory.

```sh
openupm add com.codomaster.unibugger@1.4.0
```

Unity may show **Missing Signature** for the OpenUPM download of version 1.4.0. This release has no Unity package signature. Verify the registry, package name and version against the [package manifest](../package.json). To pin a commit, replace `v1.4.0` in the Git URL with its hash.

Unity installs the UI Toolkit module and Mono.Cecil. The Editor uses Cecil for managed stripping. Reference only `Unibugger` from your own assembly definitions.

## Choose your builds

Open **Window → Unibugger → Settings**. Unity saves changes in `ProjectSettings/Unibugger.asset`. Commit that file to share settings with teammates and CI. A clean project uses the defaults until you change a value.

- **Development Build** is on by default. It controls Players built with Unity’s Development Build flag.
- **Release Build** is off by default. It controls every other Player. The two checkboxes are independent. Changing Managed Code Variant does not move a build between these categories.
- **UNIBUGGER_FORCE** takes precedence. Add it to Player Settings → Scripting Define Symbols, the active Build Profile or `BuildPlayerOptions.extraScriptingDefines` for one build.
- **Reset Panel Settings** resets the icon position and size, initial tab, FPS counter and log options. It leaves the build switches and define symbols alone.

Play Mode always has the panel. In an enabled Player, the build pipeline adds a host to the build copy of the first scene and preserves marked members for the linker. The original scenes stay unchanged. For disabled builds the pipeline removes `Unibugger.Runtime.dll` and skips the host. The small API assembly can remain so calls compile. Your own cheat code belongs to your game and may still ship. Use your own assembly constraints for code you must exclude.

<img src="Images/Settings.png" alt="Unibugger Settings" width="400">

## Before distributing

Anyone with access to an enabled build can use the panel. Remove `UNIBUGGER_FORCE` and turn off Release Build before shipping to players. Use a disposable save when trying reset or purchase actions.

## Open the panel

Tap or click the bright, stationary bug icon once. This works at launch and after you move it. After 1.5 seconds at rest the icon fades to 25% opacity. Tap a dim icon to restore full brightness, then tap again while it is bright. Dragging, holding or stopping a gliding icon leaves the panel closed.

The panel background reaches every edge of the screen. Buttons, fields and lists stay inside the safe area. Tap **Close** to return to the game.

Open **Window → Unibugger → Settings → Launcher** before entering Play Mode.

- **Position** sets the initial corner or edge midpoint. The default is top left.
- **Target Size** accepts 32–120 panel points and defaults to 56.
- **Open Cheats First** changes the initial tab from Logs to Cheats.

Upgrading from 1.3 preserves the icon position, size and initial tab. The old tap interval is ignored.

## Move the floating controls

Drag the bug icon or FPS badge with your finger or mouse. Pause before releasing for precise placement. Flick either control to let it glide, then touch it to stop it. Both controls stay inside the safe area, including after you rotate the device.

Positions last for the session, across scene changes and opening or closing the panel. Gestures still work at `Time.timeScale = 0`. Both controls receive [pointer input](#integrate-input), so move them away from any game buttons you need to use.

<img src="Images/Floating.png" alt="Bug icon while held, next to the FPS counter" width="350"> <img src="Images/FloatingIdle.png" alt="Idle icon at 25% opacity, with FPS still readable" width="350">

## Monitor FPS

1. Open the panel in the game and tap **FPS Off** next to **Close**. The button shows the average frame rate over the last half second.
2. Tap **Close**. The floating counter starts on the right. Drag it to a convenient spot.
3. To stop measuring, open any in-game tab and tap the button showing the frame rate.

This choice lasts for the session, including scene changes. To see the counter at every launch, enable **Window → Unibugger → Settings → Performance → Show FPS on Start**. It defaults to off. Builds without the panel also exclude the counter.

Unibugger divides the number of frames by elapsed real time. The reading keeps updating at `Time.timeScale = 0`. It never changes `Application.targetFrameRate`.

## Read an error

When **Error Alerts** is on, Unity errors, exceptions and failed assertions show a red notification. Tap it to open the latest retained error or dismiss it with ×. The notification hides message content. The Logs tab shows the unread count while you use Cheats.

1. In Logs, toggle Info, Warn or Error to narrow the list. Newest messages appear first. Each compact row shows the time to the millisecond, severity and up to two lines of the message.
2. Enter part of the message or stack trace. Search ignores case. Clear the search to restore all matching levels.
3. Tap a row to see its timestamp, message and available stack trace. **Copy** puts these details on the clipboard. **Back** returns to the list.
4. **Clear** beside the severity filters empties the entire local log, including hidden rows.

**Log Capacity** defaults to 500 entries and accepts 20–5000. The oldest entry is evicted first. A message is limited to 8192 characters and its stack to 16384, plus a truncation mark. Unibugger keeps a session log in memory. It does not upload log data.

If a trace is missing, check Unity’s Stack Trace Logging for that severity. To try the alert, import Quick Start and confirm **Report sample error**. Turn off Error Pause in the Console if you want the Editor to keep playing after the error.

<img src="Images/Logs.png" alt="Logs" width="245"> <img src="Images/Alert.png" alt="Error alert" width="245">

## Which members appear?

Add `using Unibugger;` and put `[Cheat]` on a static method, field or property. The panel discovers public and private static members when you open Cheats. Use a readable property or field, or a non-generic `void` method without parameters. Unsupported signatures show a hint.

- **Button** — a void method. Set `Confirm = true` to show Cancel and Confirm before running it.
- **Switch** — a bool.
- **Dropdown** — an enum.
- **Text** — a string. Submit or leave the field to apply the edit.
- **Number** — an int, float or double. Type the value or tap − and +. Min and Max clamp edits. Set both for a slider. Step controls the buttons and slider. It defaults to 1 and must be positive, with whole steps for int.
- **Live readout** — a getter without a setter, a constant or a readonly field. Keep getters fast and free of side effects.

The optional first argument sets the display name. **Group** places related controls in one section. Tap its heading to collapse it. Search by label or group to expand matching sections.

Set `GroupOrder` on any one member to order the entire section. Lower numbers appear first. Groups default to 0. If members specify different values, the smallest nonzero value wins. Ties use the group name. Use `Order` to arrange controls within a group.

<img src="Images/Cheats.png" alt="Grouped commands in Quick Start" width="260">

## Bind a scene object

Save this example as `PlayerTools.cs` and add it to an active GameObject. Turn the component off and its controls disappear. For a plain class, register the object when it becomes available and unregister the same instance when you dispose of it.

```csharp
using UnityEngine;
using Unibugger;

public sealed class PlayerTools : MonoBehaviour
{
    private enum Mode { Normal, Ghost, Flying }

    private void OnEnable() => DebugPanel.Register(this);
    private void OnDisable() => DebugPanel.Unregister(this);

    [Cheat("Mode", Group = "Player", GroupOrder = 1)]
    private Mode Movement { get; set; }

    [Cheat("Shield", Group = "Player", Order = 1)]
    private bool Shield { get; set; }

    [Cheat("Health", Group = "Player", Min = 0, Max = 100, Step = 5, Order = 2)]
    private int Health { get; set; } = 100;

    [Cheat("Status", Group = "Player", Order = 3)]
    private string Status => $"{Movement} / {Health} HP";

    [Cheat("Reset health", Group = "Player", Order = 4, Confirm = true)]
    private void ResetHealth() => Health = 100;
}
```

## Use the Editor window

Open **Window → Unibugger → Cheats**. Use the standard Unity search field, foldouts, checkboxes and numeric fields. The window follows the Editor theme, including the **Remote Configs** tab. During Play Mode, this window and the Game view share the running Editor session. A standalone Player has its own local controls.

Outside Play Mode static controls are disabled by default. Set `EditMode = true` only for an action safe to run in Edit Mode. If it changes assets or scenes, handle Undo in your Editor code.

<img src="Images/EditorCheats.png" alt="Groups and native controls in the Unity Editor Cheats window" width="416">

## Remote Configs

With [Unifetch](https://github.com/KurbanismailovZaur/Unifetch), use `configs.RegisterWithUnibugger()` from the `Unifetch.Unibugger` assembly. Dispose the returned handle before the client shuts down.

In Play Mode or an enabled Player, register one [IRemoteConfigs](../Runtime/IRemoteConfigs.cs) instance from the main thread after startup. For a component, register in `OnEnable` and unregister in `OnDisable`.

```csharp
void Connect(Unibugger.IRemoteConfigs source) => Unibugger.DebugPanel.RegisterRemoteConfigs(source);
void Disconnect(Unibugger.IRemoteConfigs source) => Unibugger.DebugPanel.UnregisterRemoteConfigs(source);
```

A new registration replaces the old one. Unregistering the previous instance leaves the current one in place. The tab is hidden without a source. You can open it in the game with `DebugPanel.OpenRemoteConfigs()` or select **Remote Configs** in **Window → Unibugger → Cheats**.

- Supply one `RemoteConfigEntry` per key, including remote-only keys. Use `null` for a missing value and `""` for an empty string. The provider computes **Effective**, with overrides taking priority over fetched values, then local defaults.
- Raise `changed` on the main thread after any change, including status and next-launch settings. Both panels refresh. Unibugger reads snapshots and delegates validation, storage, cache handling and startup to your provider.
- Select **Effective**, **Local**, **Fetched** or **Overrides**. Search by key, type or displayed layer value, ignoring case. Select a key to compare all layers. Enter a value and choose **Apply**. A failed `TryOverride` should explain the error and keep the previous value. **Remove override** returns to the underlying value.
- In **Manage**, **Local only next launch** tells the provider to clear its fetched cache and skip network requests for one launch. **Clear fetched cache** and **Clear all overrides** are separate immediate actions after confirmation. They apply to all keys, including hidden rows.

<img src="Images/RemoteConfigs.png" alt="Local and fetched values of a key" width="260">

## Integrate input

Use `DebugPanel.OpenLogs()`, `OpenCheats()` or `Close()` on the main thread after startup. Check `DebugPanel.IsEnabled` before allocating a dedicated cheat object. `IsOpen` reports visibility. If gameplay polls raw input, skip gameplay commands when `DebugPanel.BlocksInput` is true. Before starting a gesture, check `DebugPanel.BlocksPointer(screenPosition)` with pixels measured from the bottom left. With the panel closed, this covers the bug icon, the visible FPS badge, the error alert and pointer capture during dragging.

With Unity Input System, check the position where the touch began, such as `touchscreen.primaryTouch.startPosition.ReadValue()`. A fast swipe can leave the button before the first game update.
