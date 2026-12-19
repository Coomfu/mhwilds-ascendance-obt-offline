# Monster Hunter Wilds: Ascendance OBT Offline

让已结束测试的《Monster Hunter Wilds: Ascendance - OBT Version》Steam Demo（AppID `3065170`）通过进程内离线兼容层以单人离线方式运行。

项目以 MOD 便携包形式发布：解压到 demo 根目录，双击 `Play_Offline.exe` 即可。不启动本地服务、不修改 `hosts`、不安装证书，也不会替换或修改原版 `steam_api64.dll`。

## 下载

- 试用此分支时，复制 `Play_Offline.exe`、`Play_Offline.cmd`、`Controller_Layout.exe`、`README.txt` 和整个 `mhws_offline` 文件夹。请保留随包提供的 `SDL3.dll`。
- 将压缩包内容解压到 `MonsterHunterWilds.exe` 所在的 demo 根目录。
- 详细玩家说明同时附在包内的 `README.txt`。

## 快速开始

1. 完全退出正在运行的游戏。
2. 将压缩包全部内容解压到 demo 根目录，确保 `Play_Offline.exe`、`Play_Offline.cmd`、`mhws_offline\` 与 `MonsterHunterWilds.exe` 位于同一级目录。
3. 双击 `Play_Offline.exe`（推荐），也可以双击 `Play_Offline.cmd`。
4. 等待约 40 秒进入标题画面，选择 **开始游戏** → **单人在线**。
5. 如需排查问题，请查看 `mhws_offline\steam_shim_calls.log`。

> 本 MOD 可以与 REFramework 共存。直接双击启动器即可，无需将它添加到 Steam。改键请运行 `Controller_Layout.exe`。

## 手柄支持

- 游戏始终通过离线 `SteamInput006` 接收手柄输入，不再区分直接启动或从 Steam 启动，也不再传入 `/HID/UseISteamInput:False`。
- 本分支不需要打开 Steam 或拥有《荒野》本体，也不使用本体 AppID。随包的 [SDL 3.4.22](https://github.com/libsdl-org/SDL/releases/tag/release-3.4.22) 负责 DualSense 的 USB 和蓝牙通信。触摸板按下默认对应 `CCenter`，Options 对应 `CRight`。触摸坐标和体感功能取决于设备实际提供的数据。
- 多个手柄同时连接时，程序依次优先选择 DualSense、SDL3 能读到独立背键的其他手柄、第一个可用的 XInput 手柄。后两类共用 Xbox 布局，支持摇杆、十字键、A/B/X/Y、肩键、扳机、View 和 Menu，没有触摸板和体感输入。请先连接手柄再启动游戏。
- 离线键位匹配由 `mhws_offline\input_mapping.ini` 配置，按 `[dualsense]` 和 `[xinput]` 分节：左侧是游戏动作，右侧是物理输入源，填 `none` 可禁用该动作。缺失的条目或配置文件会回退到内置默认映射，修改后需重启游戏生效。
- 可通过环境变量 `MHWS_INPUT_MAPPING` 临时指定另一份配置文件；指定文件不存在时会回退到 `mhws_offline\input_mapping.ini`，仍不存在则使用内置默认映射。
- 本方案不经过 Steam Input，也不会读取或应用 Steam 中保存的改键配置。
- 可以将 `Play_Offline.exe` 添加为 Steam 非 Steam 游戏以便从大屏模式启动，但这不会改变手柄映射。
- 日志启动阶段应出现：

```text
INJECT game_args=(none)
```

- SteamInput 初始化后应出现下列之一（没有手柄时为 `backend=none connected=0`）：

```text
STEAM INPUT backend=sdl3 connected=1 controller=DualSense
STEAM INPUT backend=sdl3 connected=1 controller=XboxLayout paddles=1
STEAM INPUT backend=xinput connected=1 controller=Xbox
```

DualSense 连接后，日志中的 `gyro=1` 和 `accel=1` 表示 SDL 已启用这两种传感器。若出现 `SDL unavailable`，请检查 `mhws_offline\SDL3.dll`。此时 XInput 仍可用。

### 编辑控制器布局

1. 打开游戏根目录的 `Controller_Layout.exe`。**自动**会跟随设备切换，实时高亮按下的键。没有连接手柄时，可选择 DualSense 或 Xbox 预设。这里的选择只决定编辑哪套布局，不更改游戏选用的手柄。
2. 表格统一按 **手柄按键 → 映射到游戏动作** 显示，背键分组也使用相同的两列。点选一行或右侧手柄图后，编辑器会立即等待从手柄录入。松开已有输入，再按下要绑定的键；也可以直接点击选项手动指定，或停止录入。普通动作行用于修改该动作使用的手柄按键，普通数字动作可录入背键作为额外触发，原按键保留。背键行用于选择该背键要执行的游戏动作，例如按 × 让背键触发叉键动作。重复绑定时可选择交换或同时触发。肩键可切换分组，方向键移动，× / A 确认，○ / B 返回。
3. **背键**分组只显示设备独立上报的输入。四个背键默认分别触发左摇杆按下、右摇杆按下、L1 和 R1，都可以改键。在普通数字动作行录入背键时，该背键会作为额外触发，原按键仍然保留。DualSense Edge 的 L4 / R4 对应左右背键，L5 / R5 对应左右 Fn。Xbox Elite 的 L4 / R4 / L5 / R5 依次对应 P3 / P1 / P4 / P2。普通 DualSense 和标准 XInput 不提供独立背键。固件已映射成普通按键时，编辑器只能看到映射后的键。
4. 点击**保存布局**或按 Ctrl+S，然后重启游戏。Ctrl+Z 可撤销未保存的修改。保存已有文件时，上一版保存在同目录的 `input_mapping.ini.bak`。此工具不需要常驻。

### 手动编辑 INI

配置文件位于 `mhws_offline\input_mapping.ini`，首次进入离线 `SteamInput006` 时读取一次。文件采用 INI 格式，只覆盖写出的条目，其余条目保留内置默认值：

```ini
[dualsense]
rdown = cross
l4 = rdown
ccenter = touchpadclick

[xinput]
rdown = a
analogl = lt
```

- 背键 `l4`、`r4`、`l5`、`r5` 默认分别为 `lstickpush`、`rstickpush`、`ltrigtop`、`rtrigtop`。它们的右侧填数字动作名，示例中按左背键或 × 都会触发 `rdown`。背键不能绑定摇杆轴、模拟扳机或触摸坐标。清除数字动作会同时移除它附带的背键触发；恢复默认会恢复该动作的默认绑定以及相关背键的默认动作。
- 数字输入源：`dpadup`、`dpaddown`、`dpadleft`、`dpadright`、`triangle/y`、`cross/a`、`square/x`、`circle/b`、`l1/lb`、`r1/rb`、`l3`、`r3`、`create/back`、`options/start`、`touchpadclick`、`ps`、`mute`、`none`。
- 模拟输入源：`leftstick`、`rightstick`、`lefttrigger/l2`、`righttrigger/r2`、`touchpad`、`none`。
- 可用动作名：`lup`、`ldown`、`lleft`、`lright`、`rup`、`rdown`、`rleft`、`rright`、`cleft`、`cright`、`ccenter`、`lstickpush`、`rstickpush`、`ltrigtop`、`rtrigtop`、`axisl`、`axisr`、`analogl`、`analogr`、`touchpad`。
- 无法识别的分节、动作名或输入源会被忽略并写入日志，不影响其余配置。

## REFramework / 模组加载器

- 支持与本离线启动器同时使用；已确认 **REFramework Nightly 01471**（revision `8dc5fef4b7dd53d30543c7df84d231e776b5e518`）可配合本 MOD 正常运行。
- 将适配本 OBT Demo 的官方 `dinput8.dll` 解压到 demo 根目录（与 `MonsterHunterWilds.exe` 同级），然后照常运行 `Play_Offline.exe`，不要从 Steam 原测试条目启动。
- 进入游戏后按 `Insert` 打开或关闭 REFramework 菜单。
- 不要使用其他游戏或早期版本的 `dinput8.dll`，旧版可能导致无响应或 `UpdateTransform` 崩溃。如果之前装过旧版 REFramework，建议先删除 demo 根目录下的 `_storage_` 缓存和旧 `re2_framework_log*.txt` 后再放入新版。
- 本发布包不包含 `dinput8.dll`，需要自行下载官方 REFramework Nightly 01471 或更新版本。

## 工作原理

- `Play_Offline.exe` 检查目录结构并启动 `mhws_offline\inject_launcher.exe`。
- `inject_launcher.exe` 启动 `MonsterHunterWilds.exe`，在游戏进程内加载 `mhws_steam_shim.dll`，并重定向主程序导入表中的 Steam API 调用。
- `mhws_steam_shim.dll` 在进程内提供 Steam API 兼容、存档映射、离线 HTTP 回放、假 WebSocket、离线 `SteamInput006`（DualSense HID / Xbox XInput），以及 demo 测试期限检查的兼容处理。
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
Controller_Layout.exe
README.txt
mhws_offline/
  inject_launcher.exe
  mhws_steam_shim.dll
  SDL3.dll
  SDL3-LICENSE.txt
  input_mapping.ini
  assets/
source/
  build_all.cmd
  BUILDING.md
  controller_editor/
  launcher/
  steam_shim/
  portable/
```

- 根目录与 `mhws_offline\` 是可直接使用的发布包内容。
- `README.txt` 是随包附带的玩家使用说明。
- `source\` 包含对应可执行文件和 DLL 的源码、资源与构建脚本。

## 从源码构建

需要 Windows 10/11 x64、Visual Studio 2022 Build Tools（含“使用 C++ 的桌面开发”工作负载）、Windows SDK 和 SDL3 开发包。按 [构建说明](source/BUILDING.md) 设置 `SDL3_DIR` 后运行以下命令。

```bat
cd source
build_all.cmd
```

构建产物位于 `source\steam_shim\`、`source\launcher\` 和 `source\controller_editor\`。编辑器使用 Windows 的 .NET Framework 4.x 和 WPF。发布目录的组装方式见 [source/BUILDING.md](source/BUILDING.md)。

## English Overview

An in-process offline compatibility package for the ended *Monster Hunter Wilds: Ascendance* Steam OBT demo (AppID `3065170`).

Copy the launchers, `Controller_Layout.exe`, `README.txt` and the entire `mhws_offline` folder next to `MonsterHunterWilds.exe`. Run `Play_Offline.exe` directly. Offline `SteamInput006` works without Steam running or a license for the full game. It prioritizes DualSense over USB or Bluetooth, then SDL3 devices with independent paddles, then XInput.

Open `Controller_Layout.exe` to edit bindings. Auto follows the connected device. You can also edit either preset with no controller connected. Every row is shown as **controller input -> mapped game action**, including the Back buttons group. Selecting a row or clicking the diagram starts listening immediately. Release held inputs, press a button, or choose an option manually. A normal action row changes which controller input triggers that action. A back-button row chooses the action triggered by that back button. Digital actions can also capture a back button as an additional trigger without replacing the original. The four back buttons default to left stick click, right stick click, L1 and R1. Clearing a digital action also removes its attached back triggers. Restore default resets the selected binding and related back buttons. Standard XInput and firmware-mapped duplicates cannot expose paddles separately. Save and restart the game. Saving backs up the previous `mhws_offline\input_mapping.ini` as `input_mapping.ini.bak`. The INI file itself stores entries as `action = input`. Steam layouts are not imported.

## 说明

本项目是非官方爱好者兼容项目，与 Capcom 或 Valve/Steam 无关联。仅用于已结束 demo 的离线保存与兼容性研究，请使用自己合法持有的游戏副本。
