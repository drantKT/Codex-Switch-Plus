using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;

static partial class Lang {
    internal static bool English;
    internal static string T(string value) {
        string translated;
        return English && Strings.TryGetValue(value, out translated) ? translated : value;
    }
    static string Preference {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CodexLocalSwitcher", "language.txt"); }
    }
    internal static bool Resolve(string setting, CultureInfo system) {
        return setting=="en" || (setting!="zh" && system.TwoLetterISOLanguageName!="zh");
    }
    internal static void Initialize(string[] args) {
        string setting = null;
        if(Array.IndexOf(args,"--preview")>=0) {
            if(Array.IndexOf(args,"--en")>=0) setting="en";
            if(Array.IndexOf(args,"--zh")>=0) setting="zh";
        } else {
            try { if(File.Exists(Preference)) setting=File.ReadAllText(Preference).Trim(); }
            catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
        English=Resolve(setting,CultureInfo.CurrentUICulture);
    }
    internal static void SavePreference(string path, bool english) { File.WriteAllText(path,english?"en":"zh"); }
    internal static void Toggle(bool preview) {
        if(!preview) {
            Directory.CreateDirectory(Path.GetDirectoryName(Preference));
            SavePreference(Preference,!English);
        }
        English=!English;
    }
    internal static string WindowName(string label) {
        if(!English) return label.Replace("额度","")+"剩余";
        if(label=="每周额度")return "Weekly left";
        string span=label.Replace("额度","").Replace(" ","").Replace("小时","h").Replace("分钟","m");
        return span.Length==0?"Remaining":span+" left";
    }
    internal static string Reset(string text) {
        return !English ? text : text.Replace("重置时间未返回","Reset unavailable").Replace("重置 ","Resets ").Replace("今天","today").Replace("周一","Mon");
    }
}
