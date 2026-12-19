using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

internal sealed class Controller : IDisposable
{
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode)]
    static extern IntPtr LoadLibraryEx(string path,IntPtr file,uint flags);
    [DllImport("kernel32.dll")] static extern bool FreeLibrary(IntPtr module);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_InitSubSystem(uint flags);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_QuitSubSystem(uint flags);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_SetHint(string name, string value);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_SetGamepadEventsEnabled(byte enabled);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_SetJoystickEventsEnabled(byte enabled);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_UpdateGamepads();
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr SDL_GetGamepads(out int count);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_free(IntPtr buffer);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr SDL_OpenGamepad(uint id);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void SDL_CloseGamepad(IntPtr pad);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern int SDL_GetGamepadTypeForID(uint id);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern ushort SDL_GetGamepadProduct(IntPtr pad);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr SDL_GetGamepadName(IntPtr pad);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_GamepadConnected(IntPtr pad);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_GamepadHasButton(IntPtr pad,int index);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_GamepadHasAxis(IntPtr pad,int axis);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_GetGamepadButton(IntPtr pad,int index);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern short SDL_GetGamepadAxis(IntPtr pad,int index);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern int SDL_GetNumGamepadTouchpads(IntPtr pad);
    [DllImport("SDL3.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern byte SDL_GetGamepadTouchpadFinger(IntPtr pad,int surface,int finger,out byte down,out float horizontal,out float vertical,out float pressure);
    [DllImport("xinput1_4.dll")] static extern uint XInputGetState(uint index, out XboxState state);
    [StructLayout(LayoutKind.Sequential)]
    struct XboxState
    {
        internal uint Packet;
        internal ushort Buttons;
        internal byte LeftTrigger,RightTrigger;
        internal short LX,LY,RX,RY;
    }
    internal static readonly string[] Buttons = {
        "cross","circle","square","triangle","create","ps","options","l3","r3","l1","r1",
        "dpadup","dpaddown","dpadleft","dpadright","mute","r4","l4","r5","l5","touchpadclick"
    };
    static readonly int[] XboxMasks={4096,8192,16384,32768,32,0,16,64,128,256,512,1,2,4,8};
    internal static readonly string[] Axes={"leftstick","leftstick","rightstick","rightstick","l2","r2"};
    internal readonly HashSet<string> Capabilities=new HashSet<string>();
    internal readonly HashSet<string> Held=new HashSet<string>();
    internal string Name="";
    internal string Profile="";
    internal bool Connected { get {return Profile.Length!=0;} }
    internal bool MissingRuntime { get; private set; }
    IntPtr module, pad;
    uint slot=4;
    bool ready;
    DateTime nextScan;
    string deviceList="";

    internal Controller(string directory)
    {
        module=LoadLibraryEx(Path.Combine(directory,"SDL3.dll"),IntPtr.Zero,0x900);
        try {
            if(module!=IntPtr.Zero){
                SDL_SetHint("SDL_JOYSTICK_HIDAPI_PS5","1");
                SDL_SetHint("SDL_JOYSTICK_ENHANCED_REPORTS","1");
                ready=SDL_InitSubSystem(0x2000)!=0;
                if(ready){
                    SDL_SetGamepadEventsEnabled(0);
                    SDL_SetJoystickEventsEnabled(0);
                }
            }
        } catch(EntryPointNotFoundException) { ready=false; }
        MissingRuntime=!ready;
    }

    static string Utf8(IntPtr text)
    {
        if(text==IntPtr.Zero) return "";
        int size=0;
        while(size<512 && Marshal.ReadByte(text,size)!=0) size++;
        var bytes=new byte[size];
        Marshal.Copy(text,bytes,0,size);
        return Encoding.UTF8.GetString(bytes);
    }

    void ClosePad()
    {
        if(pad!=IntPtr.Zero) SDL_CloseGamepad(pad);
        pad=IntPtr.Zero;
        slot=4;
        Profile=Name="";
        Capabilities.Clear();
        Held.Clear();
    }

    void InspectPads()
    {
        int count;
        IntPtr ids=SDL_GetGamepads(out count);
        if(ids==IntPtr.Zero) return;
        var list=new int[count];
        try { if(count>0) Marshal.Copy(ids,list,0,count); }
        finally { SDL_free(ids); }
        string signature=String.Join(",",list);
        if(signature==deviceList) return;
        deviceList=signature;
        ClosePad();
        foreach(uint id in list.Select(number=>(uint)number).OrderByDescending(number=>SDL_GetGamepadTypeForID(number)==6)){
            IntPtr candidate=SDL_OpenGamepad(id);
            if(candidate==IntPtr.Zero){ deviceList=null; continue; }
            bool dual=SDL_GetGamepadTypeForID(id)==6;
            if(!dual && !Enumerable.Range(16,4).Any(index=>SDL_GamepadHasButton(candidate,index)!=0)){
                SDL_CloseGamepad(candidate);
                continue;
            }
            pad=candidate;
            Profile=dual?"dualsense":"xinput";
            Name=Utf8(SDL_GetGamepadName(pad));
            if(Name.Length==0) Name=dual?"DualSense":"Xbox";
            for(int index=0;index<Buttons.Length;index++){
                if(!dual && (index==5 || index==15 || index==20)) continue;
                if(dual && SDL_GetGamepadProduct(pad)==0x0ce6 && index>=16 && index<=19) continue;
                if(SDL_GamepadHasButton(pad,index)!=0) Capabilities.Add(Buttons[index]);
            }
            for(int index=0;index<Axes.Length;index++)
                if(SDL_GamepadHasAxis(pad,index)!=0) Capabilities.Add(Axes[index]);
            if(dual && SDL_GetNumGamepadTouchpads(pad)>0) Capabilities.Add("touchpad");
            return;
        }
    }

    void Scan()
    {
        nextScan=DateTime.UtcNow.AddSeconds(1);
        if(ready) InspectPads();
        if(pad!=IntPtr.Zero) return;
        XboxState state;
        for(uint index=0;index<4;index++){
            if(XInputGetState(index,out state)!=0) continue;
            slot=index;
            Profile="xinput";
            Name="Xbox  /  XInput  "+(index+1);
            for(int key=0;key<XboxMasks.Length;key++)
                if(XboxMasks[key]!=0) Capabilities.Add(Buttons[key]);
            Capabilities.UnionWith(Axes);
            return;
        }
    }

    internal void Update()
    {
        Held.Clear();
        if(ready) SDL_UpdateGamepads();
        if(pad!=IntPtr.Zero && SDL_GamepadConnected(pad)==0){ ClosePad(); deviceList=null; nextScan=DateTime.MinValue; }
        if(DateTime.UtcNow>=nextScan) Scan();
        if(pad!=IntPtr.Zero){
            for(int index=0;index<Buttons.Length;index++)
                if(Capabilities.Contains(Buttons[index]) && SDL_GetGamepadButton(pad,index)!=0) Held.Add(Buttons[index]);
            for(int index=0;index<Axes.Length;index++)
                if(Math.Abs((int)SDL_GetGamepadAxis(pad,index))>20000) Held.Add(Axes[index]);
            byte down;
            float horizontal,vertical,pressure;
            if(Capabilities.Contains("touchpad") &&
                SDL_GetGamepadTouchpadFinger(pad,0,0,out down,out horizontal,out vertical,out pressure)!=0 && down!=0)
                Held.Add("touchpad");
        } else if(slot<4) {
            XboxState state;
            if(XInputGetState(slot,out state)!=0){ ClosePad(); nextScan=DateTime.MinValue; return; }
            for(int index=0;index<XboxMasks.Length;index++)
                if((state.Buttons & XboxMasks[index])!=0) Held.Add(Buttons[index]);
            if(state.LeftTrigger>150) Held.Add("l2");
            if(state.RightTrigger>150) Held.Add("r2");
            if(Math.Abs((int)state.LX)>20000 || Math.Abs((int)state.LY)>20000) Held.Add("leftstick");
            if(Math.Abs((int)state.RX)>20000 || Math.Abs((int)state.RY)>20000) Held.Add("rightstick");
        }
    }

    public void Dispose()
    {
        ClosePad();
        if(ready) SDL_QuitSubSystem(0x2000);
        if(module!=IntPtr.Zero) FreeLibrary(module);
    }
}
