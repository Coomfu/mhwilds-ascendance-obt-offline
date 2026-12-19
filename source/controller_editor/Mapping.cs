using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

internal sealed class Mapping
{
    internal static readonly string[] Profiles = { "dualsense", "xinput" };
    internal static readonly string[] Paddles = { "l4", "r4", "l5", "r5" };
    internal static readonly string[] Axes = { "axisl", "axisr", "analogl", "analogr", "touchpad" };
    internal static readonly string[] Digital = {
        "rdown","rright","rleft","rup","ltrigtop","rtrigtop","lstickpush","rstickpush",
        "lup","ldown","lleft","lright","cleft","cright","ccenter"
    };
    static readonly string[] Sources = {
        "cross a south facesouth facebuttonbottom", "circle b east faceeast facebuttonright",
        "square x west facewest facebuttonleft", "triangle y north facenorth facebuttontop",
        "l1 lb leftshoulder leftbumper", "r1 rb rightshoulder rightbumper",
        "l3 leftstickpush lstickpush leftthumb leftstickpress", "r3 rightstickpush rstickpush rightthumb rightstickpress",
        "dpadup up dpadnorth", "dpaddown down dpadsouth", "dpadleft left dpadwest", "dpadright right dpadeast",
        "create back view share select specialleft", "options start menu specialright",
        "touchpadclick touchpadbutton touchpadpress ccenter", "mute microphone mic", "ps guide home pshome",
        "leftstick ls stickl move", "rightstick rs stickr look camera", "l2 lt lefttrigger triggerleft",
        "r2 rt righttrigger triggerright", "touchpad touch touchsurface", "none off disabled unbound"
    };
    static readonly string[] ActionAliases = {
        "axisl leftstick move", "axisr rightstick look camera", "touchpad touch touchsurface",
        "analogl lefttrigger triggerleft l2", "analogr righttrigger triggerright r2",
        "lup dpadup dpadnorth", "ldown dpaddown dpadsouth", "lleft dpadleft dpadwest", "lright dpadright dpadeast",
        "rup triangle facebuttontop north", "rdown cross facebuttonbottom south",
        "rleft square facebuttonleft west", "rright circle facebuttonright east",
        "cleft create share back specialleft", "cright options start menu specialright", "ccenter touchpadclick touchpadbutton",
        "lstickpush leftstickpush l3 leftthumb", "rstickpush rightstickpush r3 rightthumb",
        "ltrigtop leftshoulder l1", "rtrigtop rightshoulder r1"
    };
    internal static readonly Dictionary<string,string> Defaults = new Dictionary<string,string>();
    static readonly string Template;
    internal readonly string FileName;
    string original;
    readonly Dictionary<string,int> positions = new Dictionary<string,int>();
    readonly Dictionary<string,string> loaded = new Dictionary<string,string>();
    internal Dictionary<string,string> Values;
    internal bool Changed { get { return !File.Exists(FileName) || loaded.Any(pair => Values[pair.Key] != pair.Value); } }

    internal static Stream Resource(string name)
    {
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    }

    static Mapping()
    {
        using (var reader = new StreamReader(Resource("defaults.ini"))) Template = reader.ReadToEnd();
        string section = "";
        foreach (string line in Template.Split('\n')) {
            if (line.StartsWith("[")) section = line.Trim().Trim('[',']');
            if (line.StartsWith("#") || !line.Contains("=")) continue;
            string[] pair = line.Split('=');
            Defaults.Add(section + "/" + pair[0].Trim(), pair[1].Trim());
        }
    }

    static string Token(string raw)
    {
        return Regex.Replace(raw.Split('/','\\').Last().ToLowerInvariant(), "[^a-z0-9]", "");
    }

    static string Alias(string token, string[] groups)
    {
        foreach (string entry in groups) {
            string[] names = entry.Split(' ');
            if (names.Contains(token)) return names[0];
        }
        return token;
    }

    internal static string Source(string raw, string profile)
    {
        string result = Alias(Token(raw), Sources);
        if (profile == "xinput") {
            foreach (string entry in Sources) {
                string[] names = entry.Split(' ');
                if (names[0] == result && new[]{"cross","circle","triangle","square","create","options","l1","r1","l2","r2"}.Contains(result))
                    return names[1];
            }
        }
        return result;
    }

    static string Section(string line)
    {
        string section = Token(line);
        if (section == "ps5" || section == "hid") return "dualsense";
        if (section == "xbox" || section == "gamepad") return "xinput";
        return section;
    }

    static string ReadText(string path)
    {
        try { return new UTF8Encoding(false,true).GetString(File.ReadAllBytes(path)); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    internal Mapping(string path)
    {
        FileName = path;
        Load(ReadText(path));
    }

    void Load(string text)
    {
        original = text;
        positions.Clear();
        Values = new Dictionary<string,string>(Defaults);
        string[] lines = (text ?? Template).TrimStart('\uFEFF').Split('\n');
        string profile = "";
        for (int index=0; index<lines.Length; index++) {
            string line = lines[index].Split('#',';')[0].Trim();
            if (line.StartsWith("[") && line.EndsWith("]")) {
                profile = Section(line);
                continue;
            }
            int equals = line.IndexOf('=');
            if (equals < 0) continue;
            string key = Alias(Token(line.Substring(0,equals)), ActionAliases);
            string address = profile + "/" + key;
            if (!Defaults.ContainsKey(address)) continue;
            string raw = Token(line.Substring(equals+1));
            if (Paddles.Contains(key)) {
                string target = Alias(raw,ActionAliases);
                if (target != "none" && !Digital.Contains(target)) continue;
                Values[address] = target;
            } else {
                string canonical = Alias(raw,Sources);
                bool analog = new[]{"leftstick","rightstick","l2","r2","touchpad"}.Contains(canonical);
                if (canonical != "none" && (analog != Axes.Contains(key) ||
                    !Sources.Any(entry => entry.Split(' ')[0] == canonical))) continue;
                Values[address] = Source(raw,profile);
            }
            positions[address] = index;
        }
        loaded.Clear();
        foreach (var pair in Values) loaded.Add(pair.Key,pair.Value);
    }

    internal bool Save()
    {
        string text = original ?? Template;
        bool bom = text.StartsWith("\uFEFF",StringComparison.Ordinal);
        string eol = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = text.TrimStart('\uFEFF').Split('\n').ToList();
        var extra = new Dictionary<string,List<string>>();
        foreach (var pair in Values) {
            if (pair.Value == loaded[pair.Key]) continue;
            int index;
            if (positions.TryGetValue(pair.Key,out index)) {
                string line = lines[index];
                int first = line.IndexOf('=')+1;
                int last = line.IndexOfAny(new[]{'#',';','\r'},first);
                if (last == -1) last = line.Length;
                while (first<last && Char.IsWhiteSpace(line[first])) first++;
                while (last>first && Char.IsWhiteSpace(line[last-1])) last--;
                lines[index] = line.Substring(0,first) + pair.Value + line.Substring(last);
            } else {
                string[] parts = pair.Key.Split('/');
                if (!extra.ContainsKey(parts[0])) extra[parts[0]] = new List<string>();
                extra[parts[0]].Add(parts[1]+" = "+pair.Value);
            }
        }
        foreach (var group in extra) {
            int header = lines.FindLastIndex(line => {
                string part = line.Split('#',';')[0].Trim();
                return part.StartsWith("[") && part.EndsWith("]") && Section(part)==group.Key;
            });
            string ending = eol == "\r\n" ? "\r" : "";
            if (header < 0) {
                lines.Add("["+group.Key+"]"+ending);
                header = lines.Count-1;
            }
            lines.InsertRange(header+1,group.Value.Select(line=>line+ending));
        }
        string result = (bom ? "\uFEFF" : "") + String.Join("\n",lines);
        if (ReadText(FileName) != original) return false;
        string temporary = FileName+"."+Guid.NewGuid().ToString("N")+".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(FileName));
        try {
            File.WriteAllText(temporary,result,new UTF8Encoding(false));
            if (original == null) File.Move(temporary,FileName);
            else File.Replace(temporary,FileName,FileName+".bak");
        } finally {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
        Load(result);
        return true;
    }
}
