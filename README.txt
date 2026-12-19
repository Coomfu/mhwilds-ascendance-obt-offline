Monster Hunter Wilds: Ascendance OBT 离线启动包
================================================

一、使用方法
1. 先退出游戏。将压缩包内的文件解压到 Demo 根目录，更新时一并覆盖 mhws_offline 文件夹内的文件。
   解压后，demo 根目录应该同时有：
     MonsterHunterWilds.exe
     Play_Offline.exe
     Play_Offline.cmd
     mhws_offline\
   其中 Play_Offline.exe / Play_Offline.cmd 必须和 MonsterHunterWilds.exe 在同一级目录。
2. 如需 Steam Input，请先打开 Steam 并登录。双击 Play_Offline.exe（推荐）或运行 Play_Offline.cmd。
3. 等待约 40 秒进入标题画面，选择“开始游戏”，再选择“单人在线”。
4. 如需反馈问题，请保留 mhws_offline\steam_shim_calls.log，分享前请移除个人路径和账号信息。

二、Steam 与手柄
无需将 Play_Offline.exe 添加为“非 Steam 游戏”。启动器会自动选择手柄模式。

1. Steam Input
   先用拥有《怪物猎人 荒野》本体有效许可的账号登录 Steam，再双击 Play_Offline.exe。
   如需改键，请在 Steam 库中打开《怪物猎人 荒野》本体的控制器布局。
   使用 DualSense 触摸板或陀螺仪时，请同时检查手柄布局和游戏内的体感设置。
   Steam 可能显示本体正在运行并记录游玩时长。Demo 存档仍使用 3065170。
2. 本地手柄
   Steam 未运行或启动检查未通过时，游戏自动使用本地手柄输入，无需购买本体。
   此时触摸板和陀螺仪功能可能受限。切换模式时，请先退出 Demo，调整 Steam 状态后再启动 Demo。
3. 不要直接启动 Steam 库里的原测试条目；测试期结束后 Steam 可能以“游戏尚未发行”为由拦截。
4. REFramework / 模组加载器：本 MOD 本身不需要 dinput8.dll，但可以与 REFramework 共存。
   请使用适配本 OBT Demo 的官方 REFramework 版本（推荐 Nightly 01471 或更新版本）的 dinput8.dll，
   放到 demo 根目录（与 MonsterHunterWilds.exe 同级），再通过 Play_Offline.exe 启动。
   进入游戏后按 Insert 打开或关闭 REFramework 菜单。
   不要使用其他游戏或早期版本的 dinput8.dll，旧版可能导致无响应或崩溃；
   如果之前装过旧版 REFramework，建议先删除 demo 根目录下的 _storage_ 缓存和旧日志。
   本发布包不包含 dinput8.dll，需要自行下载对应的 REFramework。

三、这个包是什么
- 这是一个进程内离线兼容层，运行方式类似 MOD：只需要解压到游戏目录，
  不需要启动本地服务器，不需要 Python，不需要修改 hosts，也不需要安装证书。
- 包内不包含、也不会替换原版 steam_api64.dll；请保持 demo 目录里的
  steam_api64.dll 为原版文件。
- 所有登录、大厅、通知 WebSocket 等响应都由 mhws_steam_shim.dll 在本机进程内处理。
- 游戏账号、存档和网络仍由离线兼容层接管。手柄使用 Steam Input 或游戏的本地输入模式。
- 当前只适合单人离线研究使用，不具备真实联机功能。

四、存档位置
- 启动包会自动识别 Steam 安装位置和当前 Steam 账号，存档写入该账号自己的：
    <Steam>\userdata\<账号ID>\3065170\remote\win64_save
- 如果本机找不到可用的 Steam userdata / 账号目录（例如完全脱离 Steam 运行），
  则回退到游戏目录下的：
    mhws_offline_save\3065170\remote\win64_save

五、文件说明
Play_Offline.exe                 根目录图形启动器（推荐；也可添加到 Steam 非 Steam 游戏）
Play_Offline.cmd                 根目录命令行启动器（备用）
mhws_offline\inject_launcher.exe 手柄模式选择、进程启动与内存兼容层加载器
mhws_offline\mhws_steam_shim.dll 离线兼容层（Steam、存档、网络响应、假 WebSocket）
mhws_offline\assets\             离线回放所需的少量本地响应资源
mhws_offline\steam_shim_calls.log 运行日志（首次运行后生成）

六、卸载
删除 demo 根目录下的 Play_Offline.exe、Play_Offline.cmd 和 mhws_offline 文件夹即可。
存档位于上面的 userdata 目录，不会因为删除启动包而丢失。

English quick start
===================
Exit the demo. Extract the mod files next to MonsterHunterWilds.exe. When updating,
replace the files in mhws_offline as well. Run Play_Offline.exe directly, then
choose Start Game and Single Player Online. No non-Steam shortcut is required.

For Steam Input, sign in to Steam with a valid Monster Hunter Wilds license before
launching the demo. Edit the full game's controller layout in Steam. For DualSense
touchpad and gyro support, check that layout and the in-game motion settings.
Steam may show the full game as running and count playtime. Demo saves stay under 3065170.

If Steam is closed or the startup check fails, the demo uses native controller input.
This mode needs no full-game license. Gyro and touchpad support may be limited.
Restart the demo after opening or closing Steam to switch modes.
