Monster Hunter Wilds: Ascendance OBT 离线启动包
================================================

一、使用方法
1. 把本压缩包里的所有内容解压到 demo 根目录。
   解压后，demo 根目录应该同时有：
     MonsterHunterWilds.exe
     Play_Offline.exe
     Play_Offline.cmd
     Controller_Layout.exe
     mhws_offline\
   其中 Play_Offline.exe / Play_Offline.cmd 必须和 MonsterHunterWilds.exe 在同一级目录。
2. 先完全退出正在运行的游戏，然后双击 Play_Offline.exe（推荐），也可以双击 Play_Offline.cmd。
3. 等待约 40 秒进入标题画面，选择“开始游戏”，再选择“单人在线”。
4. 如果出错，请保留并发送 mhws_offline\steam_shim_calls.log。

二、Steam 与手柄
1. 直接双击 Play_Offline.exe 即可。离线 SteamInput006 不需要启动 Steam 或拥有《荒野》本体。
   请保留 mhws_offline 文件夹中的 SDL3.dll。它随包提供，无需另外安装。
2. 手柄识别规则：
   - DualSense（PS5）通过 SDL3 读取 USB 或蓝牙输入。触摸板按下默认绑定 CCenter，
     Options 绑定 CRight。触摸坐标和体感功能取决于设备实际提供的数据。
   - 未检测到 DualSense 时，优先选择 SDL3 能读取独立背键的手柄，否则选择第一个
     已连接的 XInput 手柄。二者共用 Xbox 布局。
     左/右摇杆、十字键、A/B/X/Y、LB/RB、LT/RT、Back/View、Start/Menu、L3/R3 均可用。
     XInput 手柄没有触摸板和陀螺仪，对应动作保持空闲。
   - 同时连接 DualSense 和其他手柄时，优先使用 DualSense。
3. 打开 Controller_Layout.exe 改键。自动模式跟随设备切换，按键时手柄图会实时高亮。
   未连接手柄时可以手动编辑 DualSense 或 Xbox 预设，选择预设不影响游戏选用的手柄。
   表格按“手柄按键 → 映射到游戏动作”显示，背键分组也使用相同的两列。
   点选一行或手柄图后会立即等待从手柄录入。松开已有输入，再按下要绑定的键；
   也可直接点击选项手动指定，或停止录入。普通动作行用于修改该动作使用的手柄按键，
   普通数字动作可录入背键作为额外触发，原按键保留。背键行用于选择该背键要执行的
   游戏动作，例如按 × 触发叉键动作。
   肩键切换分组，方向键移动，× / A 确认，○ / B 返回。重复绑定时可交换或同时触发。
   Ctrl+Z 撤销，Ctrl+S 保存。保存后关闭编辑器并重启游戏。已有文件会备份为 .ini.bak。
   四个背键默认分别触发左摇杆按下、右摇杆按下、L1 和 R1，均可改键。
   清除数字动作会同时移除它附带的背键触发；恢复默认会恢复该动作的默认绑定
   以及相关背键的默认动作。自动识别时只显示可独立读取的背键。普通 DualSense 和标准 XInput
   不提供独立背键。固件已将背键映射为普通按键时，本工具只能读取映射后的输入。
   DualSense Edge 的 L4/R4 为左、右背键，L5/R5 为左、右 Fn，具体取决于设备上报。
   Xbox Elite 的 L4/R4/L5/R5 依次对应 P3/P1/P4/P2。

   也可直接修改 mhws_offline\input_mapping.ini，文件分为 [dualsense] 和 [xinput] 两节。
   INI 文件中的左侧是游戏动作，右侧是物理输入源，填 none 可以禁用该动作；
   编辑器中则按“输入 → 动作”显示。未写出的条目沿用内置默认值，
   文件缺失时也使用内置默认映射。修改后需要重启游戏生效。
   例如：
     [dualsense]
     rdown = cross
     l4 = rdown
     ccenter = touchpadclick
     [xinput]
     rdown = a
     analogl = lt
   背键 l4/r4/l5/r5 的右侧填数字动作名或 none。上例中左背键和 × 都会触发 rdown。
   内置默认依次为 l4=lstickpush、r4=rstickpush、l5=ltrigtop、r5=rtrigtop。
   可用数字输入源：dpadup dpaddown dpadleft dpadright triangle/y cross/a square/x circle/b
     l1/lb r1/rb l3 r3 create/back options/start touchpadclick ps mute none
   可用模拟输入源：leftstick rightstick lefttrigger/l2 righttrigger/r2 touchpad none
   可用动作名：lup ldown lleft lright rup rdown rleft rright cleft cright ccenter
     lstickpush rstickpush ltrigtop rtrigtop axisl axisr analogl analogr touchpad
   也可以通过环境变量 MHWS_INPUT_MAPPING 指定另一份配置文件；指定文件不存在时回退到
   mhws_offline\input_mapping.ini。无法识别的分节、动作名或输入源会被忽略并记入日志。
   本方案不经过 Steam Input，也不会读取或应用 Steam 中保存的改键配置。
   可以把 Play_Offline.exe 添加到 Steam 作为“非 Steam 游戏”方便从大屏模式启动，但这不会改变手柄映射。
4. 请先连接好手柄再启动游戏；如果游戏运行中热插拔后没有反应，请重新启动游戏。
5. 不要直接启动 Steam 库里的原测试条目；测试期结束后 Steam 可能以“游戏尚未发行”为由拦截。
6. REFramework / 模组加载器：本 MOD 本身不需要 dinput8.dll，但可以与 REFramework 共存。
   请使用适配本 OBT Demo 的官方 REFramework 版本（推荐 Nightly 01471 或更新版本）的 dinput8.dll，
   放到 demo 根目录（与 MonsterHunterWilds.exe 同级），再通过 Play_Offline.exe 启动。
   进入游戏后按 Insert 打开或关闭 REFramework 菜单。
   不要使用其他游戏或早期版本的 dinput8.dll，旧版可能导致无响应或崩溃；
   如果之前装过旧版 REFramework，建议先删除 demo 根目录下的 _storage_ 缓存和旧日志。
   本发布包不包含 dinput8.dll，需要自行下载对应的 REFramework。
7. 如果手柄仍无反应，先检查 Windows 是否识别到该控制器，再查看
   mhws_offline\steam_shim_calls.log。启动阶段应出现：
     INJECT game_args=(none)
   SteamInput 初始化后应出现下列之一（没有手柄时为 backend=none connected=0）：
     STEAM INPUT backend=sdl3 connected=1 controller=DualSense
     STEAM INPUT backend=sdl3 connected=1 controller=XboxLayout paddles=1
     STEAM INPUT backend=xinput connected=1 controller=Xbox
   若日志里没有 INJECT game_args=(none)，说明启动器没有正确更新或被旧压缩包覆盖。

三、这个包是什么
- 这是一个进程内离线兼容层，运行方式类似 MOD：只需要解压到游戏目录，
  不需要启动本地服务器，不需要 Python，不需要修改 hosts，也不需要安装证书。
- 包内不包含、也不会替换原版 steam_api64.dll；请保持 demo 目录里的
  steam_api64.dll 为原版文件。
- 所有登录、大厅、通知 WebSocket 等响应都由 mhws_steam_shim.dll 在本机进程内处理。
- 游戏账号、存档和网络仍由离线兼容层接管；手柄由离线 SteamInput006 接管：
  SDL3 处理 DualSense 和独立背键，其余手柄使用 XInput。离线键位匹配
  由 mhws_offline\input_mapping.ini 配置，文件缺失时使用内置默认映射。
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
Controller_Layout.exe            手柄布局编辑器（可选，不需要常驻）
mhws_offline\inject_launcher.exe 进程启动与内存兼容层加载器
mhws_offline\mhws_steam_shim.dll 离线兼容层（Steam、存档、网络响应、假 WebSocket、
                                以及离线 SteamInput006）
mhws_offline\SDL3.dll            DualSense 和独立背键输入支持（SDL 3.4.22 x64）
mhws_offline\SDL3-LICENSE.txt    SDL 许可证
mhws_offline\input_mapping.ini   离线手柄键位映射配置（可修改，重启游戏生效）
mhws_offline\assets\             离线回放所需的少量本地响应资源
mhws_offline\steam_shim_calls.log 运行日志（首次运行后生成）

六、卸载
删除 demo 根目录下的 Play_Offline.exe、Play_Offline.cmd、Controller_Layout.exe 和
mhws_offline 文件夹即可。如需保留改键，先备份 input_mapping.ini。
存档位于上述存档目录，不会因为删除启动包而丢失。

Controller support
Run Play_Offline.exe directly. Offline SteamInput006 works without a running Steam
client or a license for the full game. Keep the bundled SDL3.dll in mhws_offline.
SDL3 handles DualSense USB and Bluetooth. Touchpad click maps to CCenter and Options
to CRight. Sensor availability depends on the device. If no DualSense is connected,
SDL3 devices with independent paddles take priority over standard XInput controllers.
Open Controller_Layout.exe to edit a layout. Auto follows the connected device.
The editor displays each row as "controller input -> mapped game action"; the Back
buttons group uses the same two columns. Selecting a row or clicking the diagram
starts listening immediately. Release held inputs, press a button, or choose an option
manually. A normal action row changes which controller input triggers that action. A
back-button row chooses the action triggered by that back button. A digital action can
also capture a back button as an extra trigger without replacing its original button.
The INI file itself stores each entry as "action = input". The four back buttons default
to stick clicks and L1/R1. Clearing a digital action also clears its attached back
triggers. Restore default resets related back buttons as well. Hardware duplicates and
standard XInput do not report paddles separately. Save with Ctrl+S and restart the demo.
The editor backs up the previous mhws_offline\input_mapping.ini as input_mapping.ini.bak.
This version does not read Steam controller layouts.
