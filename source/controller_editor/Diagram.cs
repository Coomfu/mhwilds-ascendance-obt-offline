using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

internal sealed class Diagram
{
    readonly Canvas surface;
    readonly Dictionary<string,Border> marks=new Dictionary<string,Border>();
    readonly Dictionary<string,Brush> ink=new Dictionary<string,Brush>();
    readonly Action<string> choose;
    readonly List<string> active=new List<string>();
    internal static SolidColorBrush ColorOf(string color)
    {
        var brush=(SolidColorBrush)new BrushConverter().ConvertFromString(color);
        brush.Freeze();
        return brush;
    }
    internal Diagram(Canvas canvas, Action<string> picker)
    {
        surface=canvas;
        choose=picker;
    }
    void Place(UIElement element,double left,double top)
    {
        Canvas.SetLeft(element,left);
        Canvas.SetTop(element,top);
        surface.Children.Add(element);
    }
    void Shape(string data,string fill,string stroke)
    {
        Place(new Path{Data=Geometry.Parse(data),Fill=ColorOf(fill),Stroke=ColorOf(stroke),StrokeThickness=1.4},0,0);
    }
    void Key(string name,string label,int horizontal,int vertical,int width,int height,int radius,string tint)
    {
        var text=new TextBlock{Text=label,FontSize=label.Length>3?10:12,FontWeight=FontWeights.Bold,
            FontFamily=new FontFamily("Segoe UI Symbol, Segoe UI"),VerticalAlignment=VerticalAlignment.Center,
            HorizontalAlignment=HorizontalAlignment.Center,Foreground=ColorOf(tint)};
        var border=new Border {Width=width,Height=height,Background=ColorOf("#152333"),
            BorderBrush=ColorOf("#678098"),BorderThickness=new Thickness(1.2),
            CornerRadius=new CornerRadius(radius),Child=text};
        if(name!=""){
            if(name!="ps" && name!="mute"){
                border.Cursor=Cursors.Hand;
                border.MouseLeftButtonUp+=delegate { choose(name); };
            }
            marks[name]=border;
            ink[name]=text.Foreground;
        }
        Place(border,horizontal-width/2.0,vertical-height/2.0);
    }
    void Stick(string name,int horizontal,int vertical,string mark)
    {
        Key("","",horizontal,vertical,54,54,27,"White");
        Key(name,mark,horizontal,vertical,40,40,20,"#A8C5DA");
    }
    internal void Draw(bool dual,bool rear,Func<string,bool> available)
    {
        surface.Children.Clear();
        marks.Clear();
        active.Clear();
        ink.Clear();
        string outline=dual?"#ACC7DB":"#7393B1";
        string shell=dual?"#7C97AD":"#3A526B";
        string white="#EAF6FF";
        Key(rear?"":"l2",dual?"L2":"LT",rear?284:76,22,56,31,12,white);
        Key(rear?"":"r2",dual?"R2":"RT",rear?76:284,22,56,31,12,white);
        Shape("M 35,81 Q 42,34 78,32 Q 104,31 130,41 L 230,41 Q 256,31 282,32 Q 318,34 325,81 C 339,127 361,220 328,224 C 306,228 275,178 255,161 Q 242,172 220,170 L 140,170 Q 118,172 105,161 C 85,178 54,228 32,224 C -1,220 21,127 35,81 Z",shell,outline);
        if(rear) {
            Shape("M 94,45 Q 142,54 180,50 Q 218,54 266,45 L 250,150 Q 180,163 110,150 Z","#283F53","#557089");
            Key("","",180,90,96,64,9,"White");
            if(available("l4")) Key("l4","L4",260,100,40,72,14,white);
            if(available("r4")) Key("r4","R4",100,100,40,72,14,white);
            if(available("l5")) Key("l5",dual?"Fn L":"L5",dual?220:288,dual?157:160,48,30,10,white);
            if(available("r5")) Key("r5",dual?"Fn R":"R5",dual?140:72,dual?157:160,48,30,10,white);
            return;
        }
        if(dual) {
            Shape("M 94,45 L 266,45 L 256,96 Q 266,124 271,148 L 324,219 Q 297,206 255,159 Q 239,170 219,168 L 141,168 Q 121,170 105,159 Q 63,206 36,219 L 89,148 Q 94,124 104,96 Z","#233446","#354F68");
            if(available("touchpadclick") || available("touchpad"))
                Key("touchpadclick","•••",180,70,120,58,12,"#81CFEE");
            if(available("mute")) Key("mute","–",180,145,25,13,6,white);
        }
        Key("l1",dual?"L1":"LB",78,40,62,18,8,white);
        Key("r1",dual?"R1":"RB",282,40,62,18,8,white);
        if(!dual || available("ps")) Key(dual?"ps":"","●",180,dual?119:68,24,24,12,white);
        Key("create",dual?"│":"▢",dual?106:149,dual?68:92,dual?15:23,24,8,white);
        Key("options",dual?"≡":"☰",dual?254:211,dual?68:92,dual?15:23,24,8,white);
        int horizontal=dual?67:118;
        int vertical=dual?95:140;
        Key("dpadup","▲",horizontal,vertical-21,20,22,5,white);
        Key("dpaddown","▼",horizontal,vertical+21,20,22,5,white);
        Key("dpadleft","◀",horizontal-21,vertical,22,20,5,white);
        Key("dpadright","▶",horizontal+21,vertical,22,20,5,white);
        Stick("leftstick",dual?122:70,dual?135:92,dual?"L3":"LS");
        Stick("rightstick",238,135,dual?"R3":"RS");
        Key("triangle",dual?"△":"Y",293,67,25,25,13,dual?"#89F3D4":"#FFE06F");
        Key("circle",dual?"○":"B",320,94,25,25,13,"#FF9797");
        Key("cross",dual?"×":"A",293,121,25,25,13,dual?"#87C7FF":"#85EC9D");
        Key("square",dual?"□":"X",266,94,25,25,13,dual?"#FFACED":"#83C9FF");
    }
    static string Position(string source)
    {
        if(source=="l3") return "leftstick";
        if(source=="r3") return "rightstick";
        if(source=="touchpad") return "touchpadclick";
        return Mapping.Source(source,"dualsense");
    }
    internal void Light(string selected,IEnumerable<string> held)
    {
        foreach(string name in active){
            Border old=marks[name];
            old.Background=ColorOf("#152333");
            old.BorderBrush=ColorOf("#678098");
            ((TextBlock)old.Child).Foreground=ink[name];
        }
        active.Clear();
        Action<string,bool> paint=(source,pressed)=>{
            string name=Position(source);
            Border mark;
            if(!marks.TryGetValue(name,out mark)) return;
            mark.Background=ColorOf(pressed?"#74E6B3":"#61CFFF");
            mark.BorderBrush=Brushes.White;
            ((TextBlock)mark.Child).Foreground=ColorOf("#10253B");
            active.Add(name);
        };
        paint(selected,false);
        foreach(string source in held) paint(source,true);
    }
}
