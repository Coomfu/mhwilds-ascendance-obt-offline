# Monster Hunter Wilds: Ascendance OBT Offline

让已结束测试的《Monster Hunter Wilds: Ascendance - OBT Version》Steam Demo（AppID `3065170`）通过进程内离线兼容层以单人离线方式运行。

项目以 MOD 便携包形式发布：解压到 demo 根目录，双击 `Play_Offline.exe` 即可。不启动本地服务、不修改 `hosts`、不安装证书，也不会替换或修改原版 `steam_api64.dll`。

## 下载

- 前往 [GitHub Releases](../../releases) 下载最新压缩包。
- 将压缩包内容解压到 `MonsterHunterWilds.exe` 所在的 demo 根目录。
- 详细玩家说明同时附在包内的 `README.txt`。

## 快速开始

1. 完全退出正在运行的游戏。
2. 将压缩包全部内容解压到 demo 根目录，确保 `Play_Offline.exe`、`Play_Offline.cmd`、`mhws_offline\` 与 `MonsterHunterWilds.exe` 位于同一级目录。
3. 双击 `Play_Offline.exe`（推荐），也可以双击 `Play_Offline.cmd`。
4. 等待约 40 秒进入标题画面，选择 **开始游戏** → **单人在线**。
5. 如需排查问题，请查看 `mhws_offline\steam_shim_calls.log`。

> 本 MOD 本身不需要 `dinput8.dll`，但可以与 REFramework 共存。不要直接启动 Steam 库中的原测试条目，测试期结束后 Steam 可能以“游戏尚未发行”为由拦截。需要从 Steam 大屏启动或配置手柄映射时，请把 `Play_Offline.exe` 添加为“非 Steam 游戏”。

## 手柄支持

- 启动器会自动向游戏传入自带的本地手柄参数：`/HID/UseISteamInput:False`。
- 游戏会跳过已被替换的 `SteamInput006` 路径，直接使用自身的本地输入模式（XInput / DirectInput / HID）。
- 如需使用 Steam Input 映射或 DualSense 支持，可将 `Play_Offline.exe` 添加为 Steam 非 Steam 游戏后从 Steam 启动。
- 日志启动阶段应出现：

```text
INJECT game_args=/HID/UseISteamInput:False
NATIVE INPUT mode active; real SteamInput bridge disabled
```

## REFramework / 模组加载器

- 支持与本离线启动器同时使用；已确认 **REFramework Nightly 01471**（revision `8dc5fef4b7dd53d30543c7df84d231e776b5e518`）可配合本 MOD 正常运行。
- 将适配本 OBT Demo 的官方 `dinput8.dll` 解压到 demo 根目录（与 `MonsterHunterWilds.exe` 同级），然后照常运行 `Play_Offline.exe`，不要从 Steam 原测试条目启动。
- 进入游戏后按 `Insert` 打开或关闭 REFramework 菜单。
- 不要使用其他游戏或早期版本的 `dinput8.dll`，旧版可能导致无响应或 `UpdateTransform` 崩溃。如果之前装过旧版 REFramework，建议先删除 demo 根目录下的 `_storage_` 缓存和旧 `re2_framework_log*.txt` 后再放入新版。
- 本发布包不包含 `dinput8.dll`，需要自行下载官方 REFramework Nightly 01471 或更新版本。

## 工作原理

- `Play_Offline.exe` 检查目录结构并启动 `mhws_offline\inject_launcher.exe`。
- `inject_launcher.exe` 以本地手柄参数启动 `MonsterHunterWilds.exe`，在游戏进程内加载 `mhws_steam_shim.dll`，并重定向主程序导入表中的 Steam API 调用。
- `mhws_steam_shim.dll` 在进程内提供 Steam API 兼容、存档映射、离线 HTTP 回放、假 WebSocket，以及 demo 测试期限检查的兼容处理。
- 所有兼容逻辑均在本机进程内完成：不依赖远程服务器，没有后台服务、本地监听端口、`hosts` 修改或证书安装，也不会上传用户文件。
- 仅用于单人离线和已结束 demo 的兼容性研究，不具备真实联机功能。

## 存档位置

- 默认使用当前 Steam 账号的目录：

```text
<Steam>\userdata\<账号ID>\3065170\remote\win64_save
```

- 如果找不到可用的 Steam `userdata` 目录，则回退到：

```text
<demo目录>\mhws_offline_save\3065170\remote\win64_save
```

删除 MOD 文件不会删除存档。建议在测试前自行备份。

## 仓库结构

```text
Play_Offline.exe
Play_Offline.cmd
README.txt
mhws_offline/
  inject_launcher.exe
  mhws_steam_shim.dll
  assets/
source/
  build_all.cmd
  BUILDING.md
  launcher/
  steam_shim/
  portable/
```

- 根目录与 `mhws_offline\` 是可直接使用的发布包内容。
- `README.txt` 是随包附带的玩家使用说明。
- `source\` 包含对应可执行文件和 DLL 的源码、资源与构建脚本。

## 从源码构建

需要 Windows 10/11 x64、Visual Studio 2022 Build Tools（含“使用 C++ 的桌面开发”工作负载）和 Windows SDK。

```bat
cd source
build_all.cmd
```

构建产物位于 `source\steam_shim\` 和 `source\launcher\`，发布目录的组装方式见 [source/BUILDING.md](source/BUILDING.md)。

## English Overview

An in-process offline compatibility package for the ended *Monster Hunter Wilds: Ascendance* Steam OBT demo (AppID `3065170`).

Download a Release archive, extract it into the demo root next to `MonsterHunterWilds.exe`, and run `Play_Offline.exe`. No local server, `hosts` edit, certificate installation, or modified `steam_api64.dll` is required. The launcher passes `/HID/UseISteamInput:False` so the game uses its native controller input path. Source code and build instructions are available in [`source/`](source/), and detailed player instructions are in `README.txt`.

## 说明

本项目是非官方爱好者兼容项目，与 Capcom 或 Valve/Steam 无关联。仅用于已结束 demo 的离线保存与兼容性研究，请使用自己合法持有的游戏副本。
