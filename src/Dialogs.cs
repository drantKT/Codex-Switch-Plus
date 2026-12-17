using System;
using System.Drawing;
using System.Windows.Forms;
partial class Window {
 Form CreateLoginDialog() {
  var dialog=NewDialog("添加账号",new Size(500,270));
  var title=new Label{Text="选择官方登录方式",Font=new Font(Font.FontFamily,21,System.Drawing.FontStyle.Bold,GraphicsUnit.Pixel),ForeColor=White,Left=24,Top=24,Width=450,Height=36};
  var help=new Label{Text="推荐使用浏览器登录。\r\n设备码登录需要账号或组织允许该功能。",ForeColor=Muted,Left=24,Top=76,Width=450,Height=58};
  var browser=new DarkButton{Text="浏览器登录",Primary=true,Left=24,Top=156,Width=215,Height=44,DialogResult=DialogResult.Yes};
  var device=new DarkButton{Text="设备码登录",Left=254,Top=156,Width=220,Height=44,DialogResult=DialogResult.No};
  var cancel=new DarkButton{Text="取消",Left=374,Top=218,Width=100,Height=32,DialogResult=DialogResult.Cancel};
  dialog.Controls.AddRange(new Control[]{title,help,browser,device,cancel});dialog.AcceptButton=browser;dialog.CancelButton=cancel;return dialog;
 }
 DialogResult ChooseLoginMethod(){using(var dialog=CreateLoginDialog())return dialog.ShowDialog(this);}
 Form NewDialog(string title,Size size){var dialog=new Form{Text=title,Font=Font,BackColor=Ink,ForeColor=White,ClientSize=size,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ShowInTaskbar=false};dialog.HandleCreated+=(s,e)=>{try{int dark=1;DwmSetWindowAttribute(dialog.Handle,20,ref dark,4);}catch{}};return dialog;}
}
