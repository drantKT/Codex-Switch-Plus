using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Window {
 static readonly Color Mint=Color.FromArgb(106,225,193);
 static void PanelFill(Graphics g,Rectangle bounds,Color fill,Color border){
  bounds.Width--;bounds.Height--;
  using(var path=Round(bounds,6))
  using(var brush=new SolidBrush(fill))
  using(var pen=new Pen(border)){
   g.FillPath(brush,path);
   g.DrawPath(pen,path);
  }
 }
 Rectangle IdentityBounds(Rectangle card){
  int width=grid.ListMode?Math.Max(211,card.Width*28/100):card.Width-24;
  return new Rectangle(card.Left+12,card.Top+9,width,48);
 }
 static string PlanName(Login login){
  return login.PlanLabel.Substring(login.PlanLabel.LastIndexOf('/')+1).Trim();
 }
 Rectangle WorkspaceTitleBounds(Login login,Rectangle identity,Font titleFont){
  int limit=Math.Max(0,NoteEditorWidth(login,identity)-24);
  int measured=TextRenderer.MeasureText(WorkspaceName(login),titleFont).Width;
  return new Rectangle(identity.Left,identity.Y,Math.Min(limit,measured),24);
 }
 int NoteEditorWidth(Login login,Rectangle identity){
  return identity.Width-TextRenderer.MeasureText(PlanName(login),Font).Width-12;
 }
 Rectangle NoteEditBounds(int index){
  var identity=IdentityBounds(grid.SurfaceBounds(index));
  using(var font=new Font(Font.FontFamily,20,FontStyle.Bold,GraphicsUnit.Pixel)){
   var title=WorkspaceTitleBounds((Login)accounts.Items[index],identity,font);
   title.Width+=24;
   return title;
  }
 }
 static void DrawPen(Graphics graphics,Point center,Color color){
  using(var pen=new Pen(color,1.5f)){
   var tip=new Point(center.X-5,center.Y+5);
   graphics.DrawPolygon(pen,new[]{tip,new Point(center.X-4,center.Y+1),
    new Point(center.X+3,center.Y-6),new Point(center.X+6,center.Y-3),
    new Point(center.X-1,center.Y+4)});
  }
 }
 void DrawCard(DrawItemEventArgs e,Login login){
  var g=e.Graphics;
  g.SmoothingMode=SmoothingMode.AntiAlias;
  int index=e.Index;
  var card=grid.SurfaceBounds(index);
  bool focus=(e.State&DrawItemState.Focus)!=0;
  bool hover=index==hoveredIndex;
  PanelFill(g,card,hover?Color.FromArgb(33,38,40):Surface,focus?Lime:IsCurrent(login)?Mint:Line);
  var identity=IdentityBounds(card);
  int left=identity.Left,width=identity.Width;
  DrawIdentity(g,login,identity,hover&&hoveredNote);
  var action=grid.ActionBounds(index);
  var quota=grid.ListMode?new Rectangle(left+width+16,card.Y+10,action.Left-left-width-32,64)
                         :new Rectangle(left,card.Y+70,width,64);
  DrawWindows(g,login.Quota,quota);
  DrawAction(g,login,action);
 }
 void DrawIdentity(Graphics g,Login login,Rectangle bounds,bool editing){
  string plan=PlanName(login);
  int planWidth=TextRenderer.MeasureText(plan,Font).Width+8;
  int right=bounds.Right;
  using(var bold=new Font(Font.FontFamily,20,FontStyle.Bold,GraphicsUnit.Pixel))
  {
   var title=WorkspaceTitleBounds(login,bounds,bold);
   TextAt(g,WorkspaceName(login),bold,title,editing?Lime:White);
   DrawPen(g,new Point(title.Right+10,title.Top+12),editing?Lime:Muted);
  }
  TextAt(g,plan,Font,new Rectangle(right-planWidth,bounds.Y,planWidth,24),Muted,TextFormatFlags.Right);
  TextAt(g,login.Email,Font,new Rectangle(bounds.X,bounds.Y+24,bounds.Width,22),Muted);
 }
 void DrawAction(Graphics g,Login login,Rectangle bounds){
  bool live=IsCurrent(login),enabled=CanSwitch(login);
  string caption=live?"●  使用中":busy?"请稍候":!enabled?"等待确认":grid.ListMode?"切换":"切换账号";
  Color background=live?Color.FromArgb(26,58,51):enabled?Lime:Line;
  PanelFill(g,bounds,background,background);
  using(var bold=new Font(Font,FontStyle.Bold))
   TextAt(g,caption,bold,bounds,live?Mint:enabled?Ink:Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.NoPadding);
 }
 void DrawWindows(Graphics g,string raw,Rectangle bounds){
  var windows=QuotaDisplay.Parse(raw);
  if(windows.Count==0){
   string message=raw.Contains("过期")?"登录已过期，请重新添加账号":raw.StartsWith("读取失败")?"读取失败，请刷新额度":raw;
   TextAt(g,message,Font,bounds,raw.StartsWith("读取失败")?Color.SandyBrown:Muted);
   return;
  }
  int count=Math.Min(2,windows.Count);
  int width=(bounds.Width-16*(count-1))/count;
  for(int i=0;i<count;i++)DrawQuota(g,windows[i],new Rectangle(bounds.X+i*(width+16),bounds.Y,width,bounds.Height));
 }
 void DrawQuota(Graphics g,QuotaDisplay q,Rectangle r){
  string label=q.Label=="额度额度"?"剩余额度":q.Label.Replace("额度","")+"剩余";
  Color tint=q.Remaining==0?Color.Salmon:q.Remaining<15?Color.SandyBrown:Mint;
  TextAt(g,label,Font,new Rectangle(r.X,r.Y,r.Width-48,26),White);
  using(var bold=new Font("Consolas",18,FontStyle.Bold,GraphicsUnit.Pixel))
   TextAt(g,q.Remaining.ToString("0.#")+"%",bold,new Rectangle(r.Right-52,r.Y,52,26),q.Remaining<15?tint:White,TextFormatFlags.Right);
  var bar=new Rectangle(r.X,r.Y+28,r.Width,5);
  using(var brush=new SolidBrush(Line))g.FillRectangle(brush,bar);
  using(var brush=new SolidBrush(tint))g.FillRectangle(brush,bar.X,bar.Y,(int)(bar.Width*q.Remaining/100),bar.Height);
  TextAt(g,q.Reset,Font,new Rectangle(r.X,r.Y+37,r.Width,26),Muted);
 }
}
