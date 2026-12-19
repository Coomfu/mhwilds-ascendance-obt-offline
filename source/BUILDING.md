# Build Instructions

This directory contains the source code for the compiled files in the release
package:

- `steam_shim/` builds `mhws_steam_shim.dll`
- `launcher/` builds `inject_launcher.exe` and `Play_Offline.exe`
- `controller_editor/` builds `Controller_Layout.exe` with WPF and embeds the portable INI defaults
- `portable/` contains the user-facing launcher script and readme

## Requirements

- Windows 10/11 x64
- Windows .NET Framework 4.x with WPF and the x64 Framework C# compiler.
  Run `controller_editor\build.cmd` from the source directory to build just the editor.
- Visual Studio 2022 Build Tools with the **Desktop development with C++**
  workload and a Windows SDK
- [SDL 3.4.22 development headers](https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/SDL3-devel-3.4.22-VC.zip).
  Extract the SDK under `source\SDL3-3.4.22` or set `SDL3_DIR` to the folder
  containing `include\SDL3\SDL_gamepad.h`. The shim resolves the SDL API at
  runtime. No import library or system-wide SDL installation is needed.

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
source\controller_editor\Controller_Layout.exe
```

`steam_shim\offline_routes.inc` is pre-generated offline response data and is
compiled directly into `mhws_steam_shim.dll`. It does not need to be regenerated
to build the project.

## Assemble the Release Package

Create the following layout in the demo root directory:

```text
Play_Offline.exe
Play_Offline.cmd
Controller_Layout.exe
README.txt
mhws_offline\
  inject_launcher.exe
  mhws_steam_shim.dll
  SDL3.dll
  SDL3-LICENSE.txt
  input_mapping.ini
  assets\
```

Copy:

- `source\launcher\Play_Offline.exe` to the demo root
- `source\controller_editor\Controller_Layout.exe` to the demo root
- `source\portable\Play_Offline.cmd` to the demo root
- `source\portable\README.txt` to the demo root
- `source\launcher\inject_launcher.exe` to `mhws_offline\`
- `source\steam_shim\mhws_steam_shim.dll` to `mhws_offline\`
- `source\portable\input_mapping.ini` to `mhws_offline\`
- `source\steam_shim\assets\` to `mhws_offline\assets\`

Keep the bundled `mhws_offline\SDL3.dll` and `mhws_offline\SDL3-LICENSE.txt`.
They are the unmodified DLL and license from the [SDL 3.4.22 x64 Windows release](https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/SDL3-3.4.22-win32-x64.zip).
The archive SHA256 is `274a51d063f1e66dc4a529af80e52e5f9de382be3f045b84f0560d76b277f417`.

`source\steam_shim\input_mapping.ini` mirrors the packaged default mapping and is
the built-in fallback reference. The runtime reads
`mhws_offline\input_mapping.ini` (or the path in `MHWS_INPUT_MAPPING`) once at
startup; missing files or entries fall back to built-in defaults.

## What the Compiled Code Does

- `Controller_Layout.exe` detects controller capabilities via SDL3 and XInput.
  It edits the mapping file and saves a .bak copy when replacing a file.
  The launcher does not run the editor.
- `Play_Offline.exe` starts `mhws_offline\inject_launcher.exe` and waits for it.
- `inject_launcher.exe` starts `MonsterHunterWilds.exe`, loads
  `mhws_steam_shim.dll` into that same process, and redirects the game's
  in-memory `steam_api64.dll` import calls to the compatibility DLL. The
  original `steam_api64.dll` on disk is not modified.
- `mhws_steam_shim.dll` implements local offline Steam API responses, local save
  mapping, in-process HTTP/WebSocket responses, and an offline `SteamInput006`
  backend. SDL3 handles DualSense USB and Bluetooth reports, touch and sensors.
  Other SDL3 controllers with independent paddles use the Xbox profile.
  XInput provides the fallback when no such device or DualSense is available.
  Action-to-control matching is loaded from `mhws_offline\input_mapping.ini`.
- The mod does not install a background service, start a local network server,
  modify `hosts`, install certificates, or upload user files.
