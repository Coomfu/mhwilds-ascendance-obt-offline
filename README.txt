Monster Hunter Wilds: Ascendance OBT 离线启动包
================================================

一、使用方法
1. 把本压缩包里的所有内容解压到 demo 根目录。
   解压后，demo 根目录应该同时有：
     MonsterHunterWilds.exe
     Play_Offline.exe
     Play_Offline.cmd
     mhws_offline\
   其中 Play_Offline.exe / Play_Offline.cmd 必须和 MonsterHunterWilds.exe 在同一级目录。
2. 先完全退出正在运行的游戏，然后双击 Play_Offline.exe（推荐），也可以双击 Play_Offline.cmd。
3. 等待约 40 秒进入标题画面，选择“开始游戏”，再选择“单人在线”。
4. 如果出错，请保留并发送 mhws_offline\steam_shim_calls.log。

二、用 Steam 启动（支持 Steam Input 手柄）
1. 保持 Steam 客户端运行并已登录；完全退出游戏后再继续。
2. 在 Steam 库中点击“添加游戏” -> “添加非 Steam 游戏”。
3. 点击“浏览”，选择 demo 根目录里的 Play_Offline.exe，然后添加。
4. 从 Steam 库启动这个“Play_Offline”条目。
5. 启动后 Play_Offline.exe 会保持后台等待，直到游戏退出，以维持 Steam 对该游戏会话的识别。
6. 打开 Steam “设置 -> 控制器”，确认已启用手柄对应的 Steam Input。
   游戏实际按 AppID 3065170 初始化 Steam，因此默认手柄布局和自定义配置以库中的
   “Monster Hunter Wilds: Ascendance Beta test”条目为准：
   右键该条目 -> 属性 -> 控制器 -> 启用 Steam 输入并选择/编辑布局。
   如有需要，也可以给 Play_Offline 快捷方式同时启用 Steam 输入。
7. 如果手柄仍无反应，请确认 Steam 客户端仍在运行，并查看
   mhws_offline\steam_shim_calls.log 启动阶段是否出现：
     REAL STEAM SteamAPI_Init -> 1
     EXPORT FindOrCreateUserInterface ... SteamInput006 -> ... (real SteamInput)
   若显示 original module unavailable、SteamAPI_Init -> 0 或 offline stub，
   说明原版 Steam 初始化失败，请检查 Steam 登录状态后重试。

三、这个包是什么
- 这是一个进程内离线兼容层，运行方式类似 MOD：只需要解压到游戏目录，
  不需要启动本地服务器，不需要 Python，不需要修改 hosts，也不需要安装证书。
- 包内不包含、也不会替换原版 steam_api64.dll；请保持 demo 目录里的
  steam_api64.dll 为原版文件。
- 所有登录、大厅、通知 WebSocket 等响应都由 mhws_steam_shim.dll 在本机进程内处理。
- 游戏账号、存档和网络仍由离线兼容层接管；SteamInput006 会优先转发到 demo 原版
  steam_api64.dll 的真实 Steam 输入接口，只有原版 Steam 初始化失败时才回退为空实现。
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
mhws_offline\inject_launcher.exe 进程启动与内存兼容层加载器
mhws_offline\mhws_steam_shim.dll 离线兼容层（Steam、存档、网络响应、假 WebSocket）
mhws_offline\assets\             离线回放所需的少量本地响应资源
mhws_offline\steam_shim_calls.log 运行日志（首次运行后生成）

六、卸载
删除 demo 根目录下的 Play_Offline.exe、Play_Offline.cmd 和 mhws_offline 文件夹即可。
存档位于上面的 userdata 目录，不会因为删除启动包而丢失。
