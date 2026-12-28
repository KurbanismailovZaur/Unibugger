# Changelog

## [1.4.0] - 2026-12-28

### Changed

- Tap the bright bug icon once to open the panel. After 1.5 seconds at rest it fades to 25% opacity. The first tap on a dim icon wakes it. Catching a moving icon stops it. **Launcher** replaces **Triple Tap** in Settings and the tap interval is retired.
- The in-game panel fills the screen with a square-cornered background. Interactive controls remain within the safe area.
- Compact log rows show milliseconds, severity and up to two lines of each message. Tap a row for the full details and stack trace.
- Each in-game cheat group keeps its heading and controls together. The Editor window uses native Unity controls and follows the Editor theme on both **Cheats** and **Remote Configs**.

### Added

- Set `GroupOrder` on one `[Cheat]` per section to arrange whole groups. `Order` still sorts individual controls inside a group.

## [1.3.0] - 2026-12-28

### Added

- Drag the bug icon and FPS counter independently with a finger or mouse. Flick either one to let it glide. Both stay inside the safe area after rotation and keep their positions across scenes in the same session.
- The bug icon fades to 15% opacity when idle. Touch it to restore full opacity and triple-tap it to open the panel.

### Changed

- The bug icon replaces the three dots and the invisible activation zone. The **Show Tap Target** option is retired. **Position** sets the initial location.
- The floating FPS counter now receives pointer input for dragging. Games polling raw input can check `DebugPanel.BlocksPointer` before starting a gesture.

## [1.2.0] - 2026-12-28

### Added

- **Show FPS on Start** in **Window → Unibugger → Settings**. The counter defaults to off, including for existing projects.
- Tap **FPS Off** in the in-game header to show the frame rate for this session. Tap the reading to turn it off. The counter works at zero time scale and lets touches pass through when the panel is closed.

### Fixed

- Projects without Unity Test Framework skip the optional Editor test assembly, avoiding missing NUnit references when the package is embedded.

## [1.1.0] - 2026-12-27

### Added

- Register an `IRemoteConfigs` source to show **Remote Configs** in the running game and the Editor's Cheats window. No remote SDK dependency is required.
- Filter by key, type, value and source. Inspect effective values, apply or remove overrides, clear the fetched cache and request a local-only next launch.

## [1.0.1] - 2026-12-26

### Fixed

- The Quick Start sample now includes **Normal speed**. Pause with **Time scale** and resume from the Editor or the running game.
- The English and Russian guides explain the sample controls and the Unity package signature warning for OpenUPM.

## [1.0.0] - 2026-12-26

### Added

- First release for Unity 6.7 (6000.7.0f1). The runtime panel and both Editor windows use UI Toolkit.
- Triple-tap a corner or the middle of an edge to open Logs or Cheats. Tap an error alert to read the message and stack trace.
- Add `[Cheat]` to static members or register an instance. A single set of controls works on a device and in Window → Unibugger → Cheats.
- Choose Development and Release builds separately. `UNIBUGGER_FORCE` includes the panel regardless of these settings.
- English and Russian guides plus a Quick Start sample.
