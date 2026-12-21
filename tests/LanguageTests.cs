using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

class LanguageTests {
    static void Assert(bool ok,string name) {
        if(!ok) throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    [STAThread] static void Main() {
        var zh = new CultureInfo("zh-CN");
        var en = new CultureInfo("en-US");
        Assert(!Lang.Resolve(null,zh) && Lang.Resolve(null,en),"system language");
        Assert(!Lang.Resolve("zh",en) && Lang.Resolve("en",zh),"manual override");
        Assert(Lang.Resolve("invalid",en),"invalid preference fallback");
        string pref=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,Guid.NewGuid()+".txt");
        try {
            Lang.English=false;
            Lang.SavePreference(pref,true);
            Assert(Lang.Resolve(File.ReadAllText(pref),zh),"reload English");
            Lang.SavePreference(pref,false);
            Assert(!Lang.Resolve(File.ReadAllText(pref),en),"reload Chinese");
        } finally { if(File.Exists(pref))File.Delete(pref); }
        Lang.Initialize(new[]{"--preview","--en"});
        Assert(QuotaSummary.CopyText("每周剩余 91% · 12-27 15:26 重置")=="Weekly left 91% · Resets 12-27 15:26","weekly copy");
        Assert(QuotaSummary.CopyText("5 小时剩余 9% · info@example.com 重置")=="5h left 9%","copy privacy");
        var label=typeof(Window).GetMethod("WorkspaceName",BindingFlags.Static|BindingFlags.NonPublic);
        foreach(string plan in new[]{"prolite","business","future"}) {
            var login=new Login{Plan=plan};
            var expected=plan=="prolite"?"Personal workspace":plan=="business"?"Team workspace":"Workspace";
            Assert((string)label.Invoke(null,new object[]{login})==expected,plan);
        }
        if(Environment.GetEnvironmentVariable("CHECK_PREVIEW")!="1")return;
        Application.EnableVisualStyles();
        for(int i=0;i<2;i++) {
            var w=new Window(true);
            var button=(Button)typeof(Window).GetField("language",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w);
            Assert(button.Text==(i==0?"简体中文":"English"),"language button");
            w.Shown+=(s,e)=>w.BeginInvoke(new Action(()=>button.PerformClick()));
            Application.Run(w);
            Assert(w.Reopen && Lang.English==(i==1),"change language");
        }
    }
}
