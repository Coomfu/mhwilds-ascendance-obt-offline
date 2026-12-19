# Monster Hunter Wilds: Ascendance OBT Offline

让已结束测试的《Monster Hunter Wilds: Ascendance - OBT Version》Steam Demo（AppID `3065170`）通过进程内离线兼容层以单人离线方式运行。

项目以 MOD 便携包形式发布：解压到 demo 根目录，双击 `Play_Offline.exe` 即可。不启动本地服务、不修改 `hosts`、不安装证书，也不会替换或修改原版 `steam_api64.dll`。

## 下载

- 在 [GitHub Releases](https://github.com/Coomfu/mhwilds-ascendance-obt-offline/releases) 下载发布包。要试用此分支的 Steam Input 功能，可直接从本分支复制 `Play_Offline.exe`、`Play_Offline.cmd`、`README.txt` 和整个 `mhws_offline\` 文件夹。
- 将这些文件放到 `MonsterHunterWilds.exe` 所在目录。更新时请同时覆盖 `mhws_offline\` 内的启动器和 DLL。
- 详细玩家说明同时附在包内的 `README.txt`。

## 快速开始

1. 完全退出正在运行的游戏。
2. 将压缩包全部内容解压到 demo 根目录，确保 `Play_Offline.exe`、`Play_Offline.cmd`、`mhws_offline\` 与 `MonsterHunterWilds.exe` 位于同一级目录。
3. 如需 Steam Input，请先登录 Steam。双击 `Play_Offline.exe`（推荐）或运行 `Play_Offline.cmd`，无需添加非 Steam 游戏。
4. 等待约 40 秒进入标题画面，选择 **开始游戏** → **单人在线**。
5. 如需排查问题，请查看 `mhws_offline\steam_shim_calls.log`。

> 本 MOD 可以与 REFramework 共存。请使用 `Play_Offline.exe` 启动，Steam 库中的原测试条目可能提示“游戏尚未发行”。

## 手柄支持

**直接运行 `Play_Offline.exe` 即可。** 启动器根据 Steam Input 是否可用自动选择手柄模式。已有的 Steam 快捷方式也可以继续使用。

| 启动前的状态 | 手柄模式 | 如何使用 |
| --- | --- | --- |
| Steam 已登录，账号有《怪物猎人 荒野》本体的有效许可，且启动检查通过 | Steam Input | 在 Steam 库中打开《荒野》本体的控制器布局进行改键。使用 DualSense 触摸板和陀螺仪时，请同时检查布局及游戏内体感设置。 |
| Steam 已退出或启动检查未通过 | 本地输入 | 沿用 Demo 自带的手柄支持，无需购买本体。触摸板和陀螺仪功能可能受限。 |

Steam Input 使用本体的 AppID `2246340`。Steam 可能显示本体正在运行并记录游玩时长。Demo 存档仍使用 `3065170`。启动器不会自动打开 Steam，切换模式需要重启 Demo。

<details>
<summary>如何确认当前手柄模式</summary>

在 `mhws_offline\steam_shim_calls.log` 中查找以下记录。

- `INJECT bridge_appid=2246340` 表示启动前检查通过。
- `STEAM INPUT manifest bind source=real result=1` 表示游戏进程已取得 `SteamInput006`，Steam 接受了 Demo 的动作表 `actionManifest\steam_input_manifest.vdf`。
- `INJECT native_input reason=...` 记录选择本地输入的原因。此时启动参数为 `/HID/UseISteamInput:False`。

分享日志前请移除个人路径和账号信息。

</details>

## REFramework / 模组加载器

- 支持与本离线启动器同时使用；已确认 **REFramework Nightly 01471**（revision `8dc5fef4b7dd53d30543c7df84d231e776b5e518`）可配合本 MOD 正常运行。
- 将适配本 OBT Demo 的官方 `dinput8.dll` 解压到 demo 根目录（与 `MonsterHunterWilds.exe` 同级），然后照常运行 `Play_Offline.exe`，不要从 Steam 原测试条目启动。
- 进入游戏后按 `Insert` 打开或关闭 REFramework 菜单。
- 不要使用其他游戏或早期版本的 `dinput8.dll`，旧版可能导致无响应或 `UpdateTransform` 崩溃。如果之前装过旧版 REFramework，建议先删除 demo 根目录下的 `_storage_` 缓存和旧 `re2_framework_log*.txt` 后再放入新版。
- 本发布包不包含 `dinput8.dll`，需要自行下载官方 REFramework Nightly 01471 或更新版本。

## 工作原理

- `Play_Offline.exe` 检查目录结构并启动 `mhws_offline\inject_launcher.exe`。
- `inject_launcher.exe` 检查 Steam Input 是否可用，选择启动参数后启动 `MonsterHunterWilds.exe`，在游戏进程内加载 `mhws_steam_shim.dll`，并重定向主程序导入表中的 Steam API 调用。
- `mhws_steam_shim.dll` 在进程内提供 Steam API 兼容、存档映射、离线 HTTP 回放、假 WebSocket，以及 demo 测试期限检查的兼容处理。
- 游戏的离线服务逻辑在本机进程内运行。Steam Input 模式会与本机 Steam 客户端通信。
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
  wilds_input.h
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

Copy `Play_Offline.exe`, `Play_Offline.cmd`, `README.txt` and the entire `mhws_offline` folder from this branch next to `MonsterHunterWilds.exe`. Run `Play_Offline.exe` directly. No non-Steam shortcut is required.

For Steam Input, first sign in to Steam with an account licensed for Monster Hunter Wilds (AppID `2246340`). Edit the full game's controller layout in Steam. For DualSense touchpad and gyro support, check that layout and the in-game motion settings. Steam may show the full game as running and count playtime. Demo saves stay under AppID `3065170`.

If Steam is closed or the startup check fails, the launcher selects native input with `/HID/UseISteamInput:False`. Native input works without a license for the full game. Touchpad and gyro support may be limited. Restart the demo to switch modes. See [build instructions](source/BUILDING.md) for details.

## 说明

本项目是非官方爱好者兼容项目，与 Capcom 或 Valve/Steam 无关联。仅用于已结束 demo 的离线保存与兼容性研究，请使用自己合法持有的游戏副本。
