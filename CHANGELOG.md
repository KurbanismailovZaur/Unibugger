# Changelog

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
