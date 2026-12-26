# Unibugger

Read Unity logs and change game values on a phone. Triple-tap a corner or the middle of an edge to open the panel. Run the same cheats from the Unity Editor during Play Mode. Both interfaces use UI Toolkit.

[Documentation in Notion](https://app.notion.com/p/mashabela/Unibugger-441b35befbee801b93d7f17d05608ce9) · [English guide](Documentation~/Guide.en.md) · [Руководство на русском](Documentation~/Guide.ru.md) · [OpenUPM](https://openupm.com/packages/com.codomaster.unibugger/)

<p>
  <img src="Documentation~/Images/Logs.png" alt="Filter messages by severity or search the stack trace" width="245">
  <img src="Documentation~/Images/Cheats.png" alt="Change inventory, player options and world settings" width="245">
</p>

## Install Unibugger 1.0.0

Requires **Unity 6.7 (6000.7.0f1) or later**. Choose one installation method.

- **Git** — In Package Manager, select **Install package from git URL** and paste `https://github.com/KurbanismailovZaur/Unibugger.git#v1.0.0`.
- **OpenUPM** — With `com.codomaster.unibugger` in the OpenUPM registry scopes, install the package by name. With the CLI, run `openupm add com.codomaster.unibugger@1.0.0`.

Unity installs the UI Toolkit module and Mono.Cecil. If you use assembly definitions, reference `Unibugger`. No scene changes are required.

## Try it

Save this as `Assets/GameCheats.cs` or import **Quick Start** from the Samples tab in Package Manager.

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

1. Enter Play Mode. Tap or click the **top-left corner** three times and open **Cheats**.
2. Drag **Time scale** to zero.
3. Choose **Window → Unibugger → Cheats**. Press **Normal speed** and watch the slider return to one.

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

**Logs** keeps a bounded local history. Tap an error alert to open the message and available stack trace. Search and filter records, copy details or clear the log. Unibugger sends no logs over the network.

## Build settings

Choose **Window → Unibugger → Settings** to move the tap zone, adjust timing, select the initial tab and configure alerts. Share `ProjectSettings/Unibugger.asset` with your team.

| Context | Default |
| --- | --- |
| Play Mode | Enabled |
| Development Build | Enabled |
| Release Build | Disabled |

The two build switches are independent. `UNIBUGGER_FORCE` in Scripting Define Symbols overrides both. **Remove that symbol and turn off Release Build before distributing your game.** The gesture is not access control. Disabled builds exclude the runtime panel assembly and host. The public API and your own game code can remain.

<img src="Documentation~/Images/Settings.png" alt="Unity Editor settings for the tap zone, alerts and build selection" width="400">

[MIT license](LICENSE.md) · [Changelog](CHANGELOG.md)
