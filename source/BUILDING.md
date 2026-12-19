# Build Instructions

This directory contains the source code for the compiled files in the release
package:

- `steam_shim/` builds `mhws_steam_shim.dll`
- `launcher/` builds `inject_launcher.exe` and `Play_Offline.exe`
- `portable/` contains the user-facing launcher script and readme

## Requirements

- Windows 10/11 x64
- Visual Studio 2022 Build Tools with the **Desktop development with C++**
  workload and a Windows SDK

The `msvc_env.cmd` script searches for an installed Visual Studio 2022
environment automatically. A Developer Command Prompt with `cl.exe` and `ml64.exe`
already on `PATH` also works.

## Build

From the `source` directory:

```bat
build_all.cmd
```

Expected outputs:

```text
source\steam_shim\mhws_steam_shim.dll
source\launcher\inject_launcher.exe
source\launcher\Play_Offline.exe
```

`steam_shim\offline_routes.inc` is pre-generated offline response data and is
compiled directly into `mhws_steam_shim.dll`. It does not need to be regenerated
to build the project.

## Assemble the Release Package

Create the following layout in the demo root directory:

```text
Play_Offline.exe
Play_Offline.cmd
mhws_offline\
  inject_launcher.exe
  mhws_steam_shim.dll
  assets\
```

Copy:

- `source\launcher\Play_Offline.exe` to the demo root
- `source\portable\Play_Offline.cmd` to the demo root
- `source\portable\README.txt` to the demo root
- `source\launcher\inject_launcher.exe` to `mhws_offline\`
- `source\steam_shim\mhws_steam_shim.dll` to `mhws_offline\`
- `source\steam_shim\assets\` to `mhws_offline\assets\`

## What the Compiled Code Does

- `Play_Offline.exe` starts `mhws_offline\inject_launcher.exe` and waits for it.
- The launcher and shim share `wilds_input.h`. The launcher checks the demo's
  `actionManifest\steam_input_manifest.vdf` and opens a short Steam API session
  using the original `steam_api64.dll`. It checks the reported AppID (2246340)
  and `SteamInput006`, then closes the session. If the check fails, it passes
  `/HID/UseISteamInput:False` for native input. No Steam shortcut is required.
- The launcher loads `mhws_steam_shim.dll` in the demo process and redirects
  the demo's in-memory Steam API imports. The original DLL on disk is unchanged.
- With Steam Input enabled, the shim verifies AppID 2246340 again and binds the
  demo's action manifest when the game requests `SteamInput006`. Steam may
  count this session as playtime for the full game. Offline HTTP/WebSocket
  responses and demo save mapping (3065170) remain local.
- The mod does not install a background service, start a local network server,
  modify `hosts`, install certificates, or upload user files.
