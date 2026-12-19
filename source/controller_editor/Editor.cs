using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

internal sealed class Editor
{
    internal readonly Window Window;
    readonly Controller controller;
    readonly Mapping mapping;
    readonly Diagram diagram;
    readonly Stack<Dictionary<string,string>> history=new Stack<Dictionary<string,string>>();
    readonly DispatcherTimer timer=new DispatcherTimer();
    readonly HashSet<string> previous=new HashSet<string>();
    readonly Dictionary<string,Button> rowButtons=new Dictionary<string,Button>();
    readonly Panel nav,rows,tabs,choices;
    bool zh=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh";
    string pin="", profile="dualsense", selected="", editing="", lastDevice="", highlight="";
    int page;
    bool listening, busy, armed;
    bool Dual { get {return profile=="dualsense";} }
    bool Live { get {return controller.Profile==profile;} }
    string Address(string key){return profile+"/"+key;}
    string Value(string key){return mapping.Values[Address(key)];}
    string T(string chinese,string english){return zh?chinese:english;}
    TextBlock Label(string name){return (TextBlock)Window.FindName(name);}
    Button Btn(string name){return (Button)Window.FindName(name);}
    Panel Area(string name){return (Panel)Window.FindName(name);}
    static readonly string[][] Groups={
        new[]{"rdown","rright","rleft","rup"},
        new[]{"lup","ldown","lleft","lright"},
        new[]{"ltrigtop","rtrigtop","analogl","analogr"},
        new[]{"axisl","axisr","lstickpush","rstickpush"},
        new[]{"cleft","cright","ccenter","touchpad"}, Mapping.Paddles
    };
    static readonly string[] Symbols={"◈","✚","◩","◉","▤","◫"};
    static readonly string[] English={"Face buttons","D-pad","Shoulders","Joysticks","Menu & touch","Back buttons"};
    static readonly string[] Chinese={"面板按键","方向键","肩键与扳机","摇杆","菜单与触摸板","背键与 Fn"};
    string Category(int index){
        if(index==4 && !Dual) return T("菜单键","Menu buttons");
        if(index==5 && !Dual) return T("背键","Back buttons");
        return zh?Chinese[index]:English[index];
    }

    internal Editor(string root)
    {
        string folder=Path.Combine(root,"mhws_offline");
        string custom=Environment.GetEnvironmentVariable("MHWS_INPUT_MAPPING");
        string file=File.Exists(custom)?Path.GetFullPath(custom):Path.Combine(folder,"input_mapping.ini");
        mapping=new Mapping(file);
        using(var stream=Mapping.Resource("Layout.xaml")) Window=(Window)XamlReader.Load(stream);
        Window.Width=Math.Min(Window.Width,SystemParameters.WorkArea.Width);
        Window.Height=Math.Min(Window.Height,SystemParameters.WorkArea.Height);
        Window.MinWidth=Math.Min(Window.Width,860);
        Window.MinHeight=Math.Min(Window.Height,532);
        controller=new Controller(folder);
        diagram=new Diagram((Canvas)Window.FindName("Pad"),ClickDiagram);
        nav=Area("Nav"); rows=Area("Rows"); tabs=Area("Tabs"); choices=Area("Choices");
        Label("Location").Text=file;
        Label("Location").ToolTip=file;
        Btn("Language").Click+=delegate {zh=!zh;Render();};
        Btn("Cancel").Click+=delegate {Dismiss();};
        Btn("Listen").Click+=delegate {Listen(!listening);};
        Btn("Clear").Click+=delegate {Assign("none");};
        Btn("Original").Click+=delegate {Restore();};
        Btn("Undo").Click+=delegate {Undo();};
        Btn("Reset").Click+=delegate {Reset();};
        Btn("Save").Click+=delegate {Save();};
        Window.PreviewKeyDown+=KeyDown;
        Window.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs args){
            if(history.Count==0 || !mapping.Changed) return;
            var reply=Ask(T("保存对布局的修改吗？","Save your layout changes?"),MessageBoxButton.YesNoCancel);
            args.Cancel=reply==MessageBoxResult.Cancel || (reply==MessageBoxResult.Yes && !Save());
        };
        Window.Closed+=delegate {timer.Stop();controller.Dispose();};
        timer.Interval=TimeSpan.FromMilliseconds(32);
        timer.Tick+=delegate {Tick();};
        Tick();
        Window.Loaded+=delegate {timer.Start();};
    }

    bool Available(string source)
    {
        if(source=="none") return true;
        string id=Mapping.Source(source,"dualsense");
        if(!Dual && (id=="ps" || id=="mute" || id=="touchpad" || id=="touchpadclick")) return false;
        return !Live || controller.Capabilities.Contains(id);
    }

    bool ShowKey(string key)
    {
        if(Mapping.Paddles.Contains(key)) return Available(key);
        if(key=="ccenter" || key=="touchpad") return Dual && Available(key=="ccenter"?"touchpadclick":"touchpad");
        return true;
    }

    string Caption(string source)
    {
        switch(Mapping.Source(source,"dualsense")){
            case "cross": return Dual?T("×  叉键","×  Cross"):"A";
            case "circle": return Dual?T("○  圆圈","○  Circle"):"B";
            case "square": return Dual?T("□  方块","□  Square"):"X";
            case "triangle": return Dual?T("△  三角","△  Triangle"):"Y";
            case "create":return Dual?"Create":"View / Back";
            case "options":return Dual?"Options":"Menu / Start";
            case "l1":return Dual?"L1":"LB";
            case "r1":return Dual?"R1":"RB";
            case "l2":return Dual?"L2":"LT";
            case "r2":return Dual?"R2":"RT";
            case "l3":return Dual?"L3":T("左摇杆按下","LS click");
            case "r3":return Dual?"R3":T("右摇杆按下","RS click");
            case "touchpadclick":return T("触摸板按下","Touchpad click");
            case "touchpad":return T("触摸板滑动","Touch surface");
            case "mute":return T("麦克风静音","Mute");
            case "leftstick":return T("左摇杆","Left stick");
            case "rightstick":return T("右摇杆","Right stick");
            case "dpadup":return T("↑  上","↑  Up");
            case "dpaddown":return T("↓  下","↓  Down");
            case "dpadleft":return T("←  左","←  Left");
            case "dpadright":return T("→  右","→  Right");
            case "l4":return Dual?T("L4  左背键","L4  Left back"):"L4  /  P3";
            case "r4":return Dual?T("R4  右背键","R4  Right back"):"R4  /  P1";
            case "l5":return Dual?T("L5  左 Fn","L5  Left Fn"):"L5  /  P4";
            case "r5":return Dual?T("R5  右 Fn","R5  Right Fn"):"R5  /  P2";
            case "none":return T("未绑定","Unbound");
            default:return source.ToUpperInvariant();
        }
    }
    string ActionName(string key)
    {
        if(key=="none" || Mapping.Paddles.Contains(key)) return Caption(key);
        return Caption(Mapping.Defaults[Address(key)])+T("动作"," action");
    }
    string BoundName(string key)
    {
        return Caption(Mapping.Paddles.Contains(key)?key:Value(key));
    }

    string Assigned(string key)
    {
        if(Mapping.Paddles.Contains(key)){
            string value=Value(key);
            return value=="none"?Caption(value):ActionName(value);
        }
        return ActionName(key);
    }

    static Button Item(string title,bool active,Action callback)
    {
        var button=new Button { Content=title,Background=Diagram.ColorOf(active?"#14668C":"#293E53"),
            Foreground=Diagram.ColorOf(active?"#FFFFFF":"#D4E3F1"),
            BorderBrush=Diagram.ColorOf(active?"#4CC7FF":"Transparent") };
        button.Click+=delegate {callback();};
        return button;
    }
    void Render()
    {
        if(editing.Length!=0) Dismiss();
        if(pin.Length>0) profile=pin;
        else if(controller.Connected) profile=controller.Profile;
        if(!Groups[page].Any(ShowKey)) page=0;
        Label("TitleLabel").Text=T("编辑控制器布局","Edit controller layout");
        Label("GroupsTitle").Text=T("输入分组","CONTROLS");
        Label("Device").Text=controller.Connected?controller.Name:
            controller.MissingRuntime?T("未检测到 SDL3","SDL3 unavailable"):T("未连接手柄","No controller connected");
        Label("Device").ToolTip=Label("Device").Text;
        ((System.Windows.Shapes.Ellipse)Window.FindName("Led")).Fill=Diagram.ColorOf(controller.Connected?"#6DE4AC":"#94A5BA");
        Btn("Language").Content=zh?"English":"中文";
        Btn("Undo").Content=T("撤销","Undo");
        Btn("Reset").Content=T("重置此布局","Reset layout");
        Btn("Save").Content=T("保存布局","Save layout");
        Btn("Undo").ToolTip="Ctrl + Z";
        Btn("Save").ToolTip="Ctrl + S";
        tabs.Children.Clear();
        foreach(string mode in new[]{"","dualsense","xinput"}){
            var tab=Item(mode==""?T("自动","Auto"):mode=="dualsense"?"DualSense":"Xbox",mode==pin,
                         delegate {pin=mode;selected="";Render();});
            tab.FontSize=14;
            tab.Height=34;
            tab.MinWidth=74;
            if(mode!=pin) tab.Background=Brushes.Transparent;
            tabs.Children.Add(tab);
        }
        nav.Children.Clear();
        for(int index=0; index<Groups.Length;index++){
            int target=index;
            if(!Groups[index].Any(ShowKey)) continue;
            var entry=Item(Symbols[index]+"    "+Category(index),index==page,delegate {ShowPage(target);});
            entry.HorizontalContentAlignment=HorizontalAlignment.Left;
            if(index!=page) entry.Background=Brushes.Transparent;
            entry.Height=55;
            entry.Margin=new Thickness(0,0,0,5);
            nav.Children.Add(entry);
        }
        Label("SectionTitle").Text=Category(page);
        Label("ColA").Text=T("手柄按键","CONTROLLER INPUT");
        Label("ColB").Text=T("映射到游戏动作","MAPPED GAME ACTION");
        Label("Model").Text=Dual?"DualSense":"Xbox";
        Label("ViewLabel").Text=page==5?T("背面","REAR"):T("正面","FRONT");
        Label("Help").Text=page==5?T("背键可以触发已有动作，原按键仍然有效。","A back button adds another way to trigger an action. The original binding still works."):
            T("左侧是当前手柄按键，右侧是对应的游戏动作。选择一行修改绑定，也可以在右侧手柄图上点选按键。",
              "The left column shows the controller input and the right column shows the mapped game action. Choose a row to rebind it, or select a control on the diagram.");
        if(Live) Label("Help").Text+="\n"+(Dual?
            T("L1 / R1 切换分组    方向键移动    × 确认    ○ 返回","L1 / R1  Groups     D-pad  Move     ×  Select     ○  Back"):
            T("LB / RB 切换分组    方向键移动    A 确认    B 返回","LB / RB  Groups     D-pad  Move     A  Select     B  Back"));
        Label("Hint").Text=!Live?
            T("当前为手动预设，显示所有可配置项。只有手柄独立上报的背键才能生效。","Editing a preset. Back buttons work only if reported separately by the device."):
            page==5?T("这里只显示手柄独立上报的背键和 Fn 键。","Only independently reported back buttons and Fn controls are shown."):
            !Mapping.Paddles.Any(Available)?T("未检测到独立背键。手柄固件映射成普通按键时，请按普通按键配置。","No separate paddle inputs detected. Hardware-mapped paddles act as normal buttons."):
            T("按下手柄按键可预览输入。背键可在左侧单独配置。","Press controls to preview inputs. Select Back buttons to assign additional actions.");
        rows.Children.Clear();
        rowButtons.Clear();
        foreach(string key in Groups[page].Where(ShowKey)){
            var row=Item("",false,delegate {Pick(key);});
            var content=new StackPanel{Orientation=Orientation.Horizontal};
            var left=new Grid{Width=214};
            left.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            left.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            bool paddle=Mapping.Paddles.Contains(key);
            string bound=paddle?key:Value(key);
            bool changed=Value(key)!=Mapping.Defaults[Address(key)];
            var title=new TextBlock {Text=Caption(bound),FontSize=17,FontWeight=FontWeights.SemiBold,
                Foreground=Diagram.ColorOf(changed && !paddle?"#79E2FF":"#F3F8FF"),TextTrimming=TextTrimming.CharacterEllipsis};
            Grid.SetRow(title,0);
            left.Children.Add(title);
            var arrow=new TextBlock {Text="→",FontSize=18,Width=24,TextAlignment=TextAlignment.Center,
                HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,
                Margin=new Thickness(140,0,0,0),Foreground=Diagram.ColorOf("#7F9BB3")};
            Grid.SetRow(arrow,0);
            left.Children.Add(arrow);
            var subtitle=new TextBlock {Text=bound=="none"?"NONE":Mapping.Source(bound,profile).ToUpperInvariant(),
                FontSize=11,Foreground=Diagram.ColorOf("#92AFC7"),Margin=new Thickness(0,3,0,0)};
            Grid.SetRow(subtitle,1);
            left.Children.Add(subtitle);
            content.Children.Add(left);
            content.Children.Add(new Border{Width=26});
            var right=new StackPanel{Width=196,VerticalAlignment=VerticalAlignment.Center};
            string target=paddle?Value(key):key;
            right.Children.Add(new TextBlock {Text=Assigned(key),FontSize=16,FontWeight=FontWeights.SemiBold,
                Foreground=Diagram.ColorOf(changed && paddle?"#79E2FF":"#DAEAF6"),TextTrimming=TextTrimming.CharacterEllipsis});
            right.Children.Add(new TextBlock {Text=target=="none"?"NONE":target.ToUpperInvariant(),
                FontSize=11,Foreground=Diagram.ColorOf("#92AFC7"),Margin=new Thickness(0,3,0,0),TextTrimming=TextTrimming.CharacterEllipsis});
            content.Children.Add(right);
            row.Height=76;
            row.Margin=new Thickness(0,0,0,8);
            row.HorizontalContentAlignment=HorizontalAlignment.Left;
            row.Content=content;
            row.MouseEnter+=delegate {SelectKey(key);};
            row.GotKeyboardFocus+=delegate {SelectKey(key);};
            rowButtons[key]=row;
            rows.Children.Add(row);
        }
        diagram.Draw(Dual,page==5,Available);
        if(!rowButtons.ContainsKey(selected)) selected=Groups[page].First(ShowKey);
        SelectKey(selected);
        UpdateStatus();
    }
    void UpdateStatus()
    {
        Btn("Undo").IsEnabled=history.Count!=0;
        Btn("Save").IsEnabled=mapping.Changed;
        Label("Status").Text=mapping.Changed?T("有未保存的布局更改","Unsaved changes"):
            T("离线布局   ·   保存后重启游戏生效","Offline layout   ·   Restart the game after saving");
    }
    void ShowPage(int number)
    {
        page=number;
        selected="";
        Render();
        rowButtons[selected].Focus();
    }
    void SelectKey(string key)
    {
        if(!rowButtons.ContainsKey(key)) return;
        selected=key;
        foreach(var pair in rowButtons) pair.Value.Background=Diagram.ColorOf(pair.Key==key?"#205B7D":"#293E53");
        highlight=page==5?key:Value(key);
        PreviewInput();
    }
    void PreviewInput()
    {
        var held=Live?controller.Held:new HashSet<string>();
        diagram.Light(highlight,held);
        string physical=held.FirstOrDefault();
        Label("FocusLabel").Text=physical==null?T("当前映射","CURRENT MAPPING"):T("实时输入","LIVE INPUT");
        Label("FocusValue").Text=physical==null?BoundName(selected)+"   →   "+Assigned(selected):String.Join("  +  ",held.Select(Caption));
    }
    void ClickDiagram(string source)
    {
        if(source=="leftstick" && page==3 && selected=="lstickpush") source="l3";
        if(source=="rightstick" && page==3 && selected=="rstickpush") source="r3";
        if(source=="touchpadclick" && (!Available("touchpadclick") || selected=="touchpad")) source="touchpad";
        string canonical=Mapping.Source(source,"dualsense");
        var visible=Groups.SelectMany(group=>group).Where(ShowKey).ToList();
        string action=visible.FirstOrDefault(key=>
            Mapping.Paddles.Contains(key)?key==source:Mapping.Source(Value(key),"dualsense")==canonical);
        if(action==null)
            action=visible.FirstOrDefault(key=>!Mapping.Paddles.Contains(key) &&
                Mapping.Source(Mapping.Defaults[Address(key)],"dualsense")==canonical);
        if(action==null) return;
        page=Array.FindIndex(Groups,group=>group.Contains(action));
        selected=action;
        Render();
        Pick(action);
    }

    IEnumerable<string> Inputs()
    {
        if(Mapping.Paddles.Contains(editing)) return Mapping.Digital.Where(ShowKey);
        if(Mapping.Axes.Contains(editing)) return Controller.Axes.Distinct().Concat(new[]{"touchpad"}).Where(Available);
        return Controller.Buttons.Where(Available);
    }

    void Pick(string key)
    {
        SelectKey(key);
        editing=key;
        bool paddle=Mapping.Paddles.Contains(key);
        Label("PickerTitle").Text=(paddle?Caption(key):ActionName(key))+
            (paddle?T("    /    选择游戏动作","    /    Choose game action"):T("    /    选择手柄按键","    /    Choose controller input"));
        Btn("Clear").Content=T("清除绑定","Unbind");
        Btn("Original").Content=T("恢复默认","Use default");
        Btn("Listen").Visibility=Live?Visibility.Visible:Visibility.Collapsed;
        Area("Main").IsEnabled=false;
        Area("Overlay").Visibility=Visibility.Visible;
        choices.Children.Clear();
        Button current=null;
        foreach(string source in Inputs()){
            string value=paddle?source:Mapping.Source(source,profile);
            var option=Item(paddle?ActionName(source):Caption(source),value==Value(key),delegate {Assign(value);});
            option.Height=52;
            option.Margin=new Thickness(4);
            option.FontSize=15;
            choices.Children.Add(option);
            if(value==Value(key)) current=option;
        }
        Listen(Live);
        (current??Btn("Original")).Focus();
    }

    void Listen(bool on)
    {
        listening=on;
        armed=controller.Held.Count==0;
        Btn("Listen").Content=on?T("停止录入","Stop listening"):T("从手柄录入","Listen for input");
        Label("PickerHint").Text=on?
            (Mapping.Axes.Contains(editing)?T("松开所有按键，再拨动摇杆、按压扳机或触摸面板。","Release all controls, then move a stick, squeeze a trigger or touch the pad."):
            Mapping.Paddles.Contains(editing)?T("松开所有按键，再按下想让此背键执行的操作，例如按 × 将触发叉键动作；也可以直接选择下方动作。","Release all controls, then press the button whose action this paddle should trigger, or choose an action below."):
            T("松开所有按键，再按下要绑定到此动作的手柄按键，包括背键；也可以直接选择下方选项。","Release all controls, then press the controller input to bind to this action, including a back button, or choose an option below.")):
            Mapping.Paddles.Contains(editing)?T("选择背键要触发的游戏动作，原按键仍然有效。","Select an additional action. Its original binding stays active."):
            T("选择用于触发该动作的输入。","Choose the physical input for this action.");
    }

    void Dismiss()
    {
        listening=false;
        editing="";
        Area("Overlay").Visibility=Visibility.Collapsed;
        Area("Main").IsEnabled=true;
        rowButtons[selected].Focus();
    }

    MessageBoxResult Ask(string message,MessageBoxButton buttons)
    {
        busy=true;
        try {return MessageBox.Show(Window,message,Window.Title,buttons);}
        finally {busy=false;}
    }

    void Snapshot()
    {
        history.Push(new Dictionary<string,string>(mapping.Values));
    }

    void Assign(string value)
    {
        if(editing=="") return;
        bool attached=value=="none" && Mapping.Digital.Contains(editing) &&
            Mapping.Paddles.Any(paddle=>Value(paddle)==editing);
        if(Value(editing)==value && !attached){ Dismiss();return; }
        if(value!="none" && Mapping.Paddles.Contains(value)){
            AssignPaddle(value,editing);
            return;
        }
        if(value=="none" && Mapping.Digital.Contains(editing)){
            Snapshot();
            mapping.Values[Address(editing)]=value;
            foreach(string paddle in Mapping.Paddles){
                if(Value(paddle)==editing) mapping.Values[Address(paddle)]=value;
            }
            Render();
            rowButtons[selected].Focus();
            return;
        }
        string swap=null;
        if(value!="none" && !Mapping.Paddles.Contains(editing)){
            var conflicts=Groups.SelectMany(group=>group).Where(key=>ShowKey(key) &&
                !Mapping.Paddles.Contains(key) && key!=editing && Value(key)==value).ToList();
            if(conflicts.Count!=0){
                Listen(false);
                string names=String.Join(", ",conflicts.Select(ActionName));
                var answer=Ask(T("此输入已绑定到 "+names+"。是否与第一个动作交换绑定？选择“否”将同时触发多个动作。",
                    "Already bound to "+names+". Swap with the first action? Choose No to trigger both."),
                    MessageBoxButton.YesNoCancel);
                if(answer==MessageBoxResult.Cancel) return;
                if(answer==MessageBoxResult.Yes) swap=conflicts[0];
            }
        }
        Snapshot();
        if(swap!=null) mapping.Values[Address(swap)]=Value(editing);
        mapping.Values[Address(editing)]=value;
        Render();
        rowButtons[selected].Focus();
    }

    void AssignPaddle(string paddle,string action)
    {
        if(!Mapping.Paddles.Contains(paddle) || !Mapping.Digital.Contains(action)) return;
        if(Value(paddle)==action){ Dismiss();return; }
        Snapshot();
        mapping.Values[Address(paddle)]=action;
        Render();
        rowButtons[selected].Focus();
    }

    void Restore()
    {
        if(editing=="") return;
        if(Mapping.Paddles.Contains(editing)){
            Assign(Mapping.Defaults[Address(editing)]);
            return;
        }
        bool changed=Value(editing)!=Mapping.Defaults[Address(editing)] ||
            (Mapping.Digital.Contains(editing) && Mapping.Paddles.Any(paddle=>
                Value(paddle)!=Mapping.Defaults[Address(paddle)] &&
                (Value(paddle)==editing || Mapping.Defaults[Address(paddle)]==editing)));
        if(!changed){ Dismiss();return; }
        Snapshot();
        mapping.Values[Address(editing)]=Mapping.Defaults[Address(editing)];
        if(Mapping.Digital.Contains(editing)){
            foreach(string paddle in Mapping.Paddles){
                if(Value(paddle)==editing || Mapping.Defaults[Address(paddle)]==editing)
                    mapping.Values[Address(paddle)]=Mapping.Defaults[Address(paddle)];
            }
        }
        Render();
        rowButtons[selected].Focus();
    }

    void Capture(string input)
    {
        if(input==null) return;
        if(Mapping.Paddles.Contains(editing)){
            string action=null;
            if(Mapping.Paddles.Contains(input)){
                string current=Value(input);
                if(current!="none") action=current;
            } else {
                string canonical=Mapping.Source(input,"dualsense");
                action=Mapping.Digital.FirstOrDefault(key=>Mapping.Source(Value(key),"dualsense")==canonical);
                if(action==null)
                    action=Mapping.Digital.FirstOrDefault(key=>Mapping.Source(Mapping.Defaults[Address(key)],"dualsense")==canonical);
            }
            if(action!=null) Assign(action);
            return;
        }
        Assign(Mapping.Paddles.Contains(input)?input:Mapping.Source(input,profile));
    }

    void Undo()
    {
        if(history.Count==0) return;
        mapping.Values=history.Pop();
        Render();
    }

    void Reset()
    {
        var visible=Groups.SelectMany(group=>group).Where(ShowKey).Select(Address).ToList();
        if(!visible.Any(address=>mapping.Values[address]!=Mapping.Defaults[address])) return;
        if(Ask(T("恢复当前布局中所有可见分组的默认绑定？","Reset all visible groups in this layout?"),
            MessageBoxButton.YesNo)!=MessageBoxResult.Yes) return;
        Snapshot();
        foreach(string address in visible) mapping.Values[address]=Mapping.Defaults[address];
        Render();
    }

    bool Save()
    {
        if(!mapping.Changed) return true;
        try {
            if(!mapping.Save()){
                Ask(T("配置文件已被其他程序修改，未覆盖。请重新打开编辑器后再修改。",
                    "The file was changed externally. Reopen the editor to load the latest bindings."),MessageBoxButton.OK);
                return false;
            }
            history.Clear();
            UpdateStatus();
            Label("Status").Text=T("布局已保存   ·   重启游戏生效","Layout saved   ·   Restart the game to apply");
            return true;
        } catch(Exception error){
            Ask(T("无法保存布局\n","Could not save the layout\n")+error.Message,MessageBoxButton.OK);
            return false;
        }
    }

    void KeyDown(object sender,KeyEventArgs args)
    {
        if(busy) return;
        if(args.Key==Key.Escape && editing!=""){
            if(listening) Listen(false);
            else Dismiss();
        } else if(editing=="" && Keyboard.Modifiers==ModifierKeys.Control && args.Key==Key.S) Save();
        else if(editing=="" && Keyboard.Modifiers==ModifierKeys.Control && args.Key==Key.Z) Undo();
        else return;
        args.Handled=true;
    }

    void Navigate(string input)
    {
        if(input==null) return;
        if(input=="circle"){
            if(editing!="") Dismiss();
            else rowButtons[selected].Focus();
            return;
        }
        if(editing=="" && (input=="l1" || input=="r1")){
            int next=page;
            do {next=(next+(input=="l1"?-1:1)+Groups.Length)%Groups.Length;}
            while(!Groups[next].Any(ShowKey));
            ShowPage(next);
            return;
        }
        var current=Keyboard.FocusedElement as Button;
        if(current==null || !current.IsVisible || !current.IsEnabled)
            current=editing==""?rowButtons[selected]:choices.Children.OfType<Button>().FirstOrDefault();
        if(current==null) return;
        if(input=="cross"){
            current.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return;
        }
        FocusNavigationDirection direction;
        switch(input){
            case "dpadup":direction=FocusNavigationDirection.Up;break;
            case "dpaddown":direction=FocusNavigationDirection.Down;break;
            case "dpadleft":direction=FocusNavigationDirection.Left;break;
            case "dpadright":direction=FocusNavigationDirection.Right;break;
            default:return;
        }
        current.MoveFocus(new TraversalRequest(direction));
    }

    void Tick()
    {
        if(busy) return;
        controller.Update();
        string signature=controller.Profile+"|"+controller.Name+"|"+String.Join(",",controller.Capabilities);
        if(lastDevice!=signature){
            lastDevice=signature;
            Render();
            previous.Clear();
            previous.UnionWith(controller.Held);
            return;
        }
        if(previous.SetEquals(controller.Held)) return;
        if(Live && Window.IsActive){
            if(!listening) Navigate(controller.Held.FirstOrDefault(key=>!previous.Contains(key)));
            else if(controller.Held.Count==0) armed=true;
            else if(armed){
                string input=controller.Held.FirstOrDefault(key=>!previous.Contains(key));
                bool accepted=input!=null && (Mapping.Paddles.Contains(editing)?
                    Controller.Buttons.Contains(input):Inputs().Contains(input));
                if(accepted) Capture(input);
            }
        }
        previous.Clear();
        previous.UnionWith(controller.Held);
        PreviewInput();
    }

    [STAThread]
    static void Main()
    {
        try {
            var application=new Application();
            application.Run(new Editor(AppDomain.CurrentDomain.BaseDirectory).Window);
        } catch(Exception error){
            MessageBox.Show(error.GetBaseException().Message,"Controller Layout",MessageBoxButton.OK,MessageBoxImage.Error);
        }
    }
}
