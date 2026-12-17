using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
partial class Window {
 static readonly Color Ink=Color.FromArgb(17,20,22), Surface=Color.FromArgb(26,30,32), Line=Color.FromArgb(61,67,68), Muted=Color.FromArgb(157,167,166), White=Color.FromArgb(242,245,240), Lime=Color.FromArgb(211,245,112);
 const int OuterInset=8;
 const int GridHalfGap=4;
 const int ToolbarControlHeight=42;
 const int ToolbarHeight=ToolbarControlHeight+4;
 const int FooterHeight=34;
 readonly DarkButton mode=new DarkButton();
 ScrollRail rail;
 bool fitting, resizing, manualHeight;
 int dragEdge;
 Point dragStart;
 Rectangle dragBounds;
 int resizeStartHeight;
 readonly TextBox search=new TextBox();
 readonly TextBox noteEditor=new TextBox();
 Login editingNote;
 string statusBeforeNote;
 readonly Label accountCount=new Label();

 AccountGrid grid;
 int hoveredIndex=-1;bool hoveredNote;
 readonly ToolTip tips=new ToolTip{AutoPopDelay=7000,InitialDelay=400,ReshowDelay=150};
 List<Login> allAccounts=new List<Login>();
 string currentKey="";
 static GraphicsPath Round(Rectangle r,int radius) {var p=new GraphicsPath();int d=radius*2;p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
 static void TextAt(Graphics g,string text,Font f,Rectangle r,Color color,TextFormatFlags flags=TextFormatFlags.Left) {TextRenderer.DrawText(g,text,f,r,color,flags|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);}
 void BuildInterface() {
  Text="ChatGPT Codex Switch · v"+Application.ProductVersion+" · 账号管理"+(preview?" · 预览":"");Font=new Font("Microsoft YaHei UI",18,FontStyle.Regular,GraphicsUnit.Pixel);BackColor=Ink;ForeColor=White;
  using(var stream=typeof(Window).Assembly.GetManifestResourceStream("CodexSwitch.ico"))
  using(var icon=new Icon(stream))
   Icon=(Icon)icon.Clone();
  FormBorderStyle=FormBorderStyle.None;
  AutoScaleMode=AutoScaleMode.None;
  StartPosition=FormStartPosition.CenterScreen;
  MinimumSize=new Size(840,176);
  ClientSize=new Size(Math.Min(1160,Screen.PrimaryScreen.WorkingArea.Width),300);
  layout.Dock=DockStyle.Fill;layout.Padding=new Padding(OuterInset-GridHalfGap,OuterInset,OuterInset-GridHalfGap,OuterInset);layout.ColumnCount=1;layout.RowCount=7;
  foreach(int h in new[]{ToolbarHeight,0,-1,0,0,FooterHeight,0})
   layout.RowStyles.Add(new RowStyle(h<0?SizeType.Percent:SizeType.Absolute,h<0?100:h));
  layout.Paint+=(sender,e)=>{
   ControlPaint.DrawBorder(e.Graphics,layout.ClientRectangle,Color.FromArgb(77,84,86),ButtonBorderStyle.Solid);
  };
  var heading=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};
  heading.Paint+=(sender,e)=>DrawBrand(e.Graphics);
  heading.MouseDown+=(sender,e)=>{if(e.Button==MouseButtons.Left){ReleaseCapture();SendMessage(Handle,0xA1,(IntPtr)2,IntPtr.Zero);}};
  accountCount.ForeColor=Muted;accountCount.SetBounds(300,0,100,ToolbarControlHeight);
  accountCount.TextAlign=ContentAlignment.MiddleLeft;heading.Controls.Add(accountCount);
  var searchBox=BuildSearchBox();
  heading.Controls.Add(searchBox);
  var minimize=new DarkButton{AccessibleName="最小化",DrawGlyph=DrawMinus};
  var close=new DarkButton{AccessibleName="关闭",DrawGlyph=DrawCross,Danger=true};
  SetButton(mode,"列表视图",94);SetButton(add,"添加账号",96);SetButton(refresh,"刷新额度",96);
  SetButton(minimize,"",ToolbarControlHeight);SetButton(close,"",ToolbarControlHeight);
  tips.SetToolTip(minimize,"最小化");tips.SetToolTip(close,"关闭");
  minimize.Click+=(sender,e)=>WindowState=FormWindowState.Minimized;
  close.Click+=(sender,e)=>Close();
  mode.Click+=(sender,e)=>{
   grid.ToggleMode();mode.Text=grid.ListMode?"卡片视图":"列表视图";
   FitRows();grid.Focus();
  };
  var buttons=new Button[]{mode,add,refresh,minimize,close};
  heading.Controls.AddRange(buttons);
  heading.Resize+=(sender,e)=>{
   int right=heading.Width-GridHalfGap;
   foreach(var b in buttons.Reverse()){
    b.SetBounds(right-b.Width,0,b.Width,ToolbarControlHeight);right-=b.Width+8;
   }
   bool showCount=right>=450;
   accountCount.Visible=showCount;
   int left=showCount?408:300;
   searchBox.SetBounds(left,0,Math.Max(1,right-left),ToolbarControlHeight);
   heading.Invalidate();
  };
  accounts.Dock=DockStyle.Fill;accounts.BorderStyle=BorderStyle.None;accounts.BackColor=Ink;accounts.ForeColor=White;accounts.DrawMode=DrawMode.OwnerDrawFixed;accounts.ItemHeight=94;accounts.IntegralHeight=false;accounts.AccessibleName="账号和工作区列表";accounts.DrawItem+=DrawAccount;
  var listHost=new Panel{Dock=DockStyle.Fill,BackColor=Ink,Margin=Padding.Empty};grid=new AccountGrid(accounts,DrawAccount){Dock=DockStyle.Fill};rail=new ScrollRail(grid){Dock=DockStyle.Right,Visible=false};accounts.Visible=false;listHost.Controls.Add(accounts);listHost.Controls.Add(grid);listHost.Controls.Add(rail);
  accounts.SelectedIndexChanged+=(s,e)=>UpdateSelection();accounts.Resize+=(s,e)=>accounts.Invalidate();if(grid!=null)grid.Invalidate();
  InitializeNoteEditor();
  grid.Paint+=(s,e)=>{
   if(accounts.Items.Count!=0)return;
   string message=search.TextLength>0?"没有找到匹配的工作区，按 Esc 清空搜索":"点击「添加账号」登录第一个工作区";
   TextAt(e.Graphics,message,Font,grid.ClientRectangle,Muted,TextFormatFlags.HorizontalCenter);
  };
  grid.MouseEnter+=(sender,e)=>{if(!resizing)layout.Cursor=Cursors.Default;};
  heading.MouseEnter+=(sender,e)=>{if(!resizing)layout.Cursor=Cursors.Default;};
  grid.MouseMove+=(sender,e)=>{
   if(!resizing&&layout.Cursor!=Cursors.Default)layout.Cursor=Cursors.Default;
   int i=grid.IndexFromPoint(e.Location);
   bool edit=i>=0&&!busy&&NoteEditBounds(i).Contains(e.Location);
   if(hoveredIndex!=i||hoveredNote!=edit){
    hoveredIndex=i;hoveredNote=edit;grid.Invalidate();
    tips.SetToolTip(grid,i<0?"":edit?"修改账号备注（F2）":Identity((Login)accounts.Items[i]));
   }
   grid.Cursor=edit||(i>=0&&grid.ActionBounds(i).Contains(e.Location)&&CanSwitch((Login)accounts.Items[i]))?Cursors.Hand:Cursors.Default;
  };
  grid.MouseLeave+=(sender,e)=>{hoveredIndex=-1;hoveredNote=false;grid.Invalidate();};
  int pressed=-1,notePressed=-1;
  grid.MouseDown+=(sender,e)=>{
   int i=grid.IndexFromPoint(e.Location);
   notePressed=e.Button==MouseButtons.Left&&i>=0&&NoteEditBounds(i).Contains(e.Location)?i:-1;
   pressed=e.Button==MouseButtons.Left&&i>=0&&grid.ActionBounds(i).Contains(e.Location)?i:-1;
  };
  grid.MouseUp+=(sender,e)=>{
   int index=grid.IndexFromPoint(e.Location);
   int edit=notePressed;notePressed=-1;
   if(e.Button==MouseButtons.Left&&index>=0&&index==edit&&NoteEditBounds(index).Contains(e.Location)){
    accounts.SelectedIndex=index;
    BeginNoteEdit(index);
    return;
   }
   int i=pressed;pressed=-1;
   if(i>=0&&i==grid.IndexFromPoint(e.Location)&&grid.ActionBounds(i).Contains(e.Location))RequestSwitch(i);
  };
  grid.KeyDown+=(sender,e)=>{
   if(e.KeyCode==Keys.F2&&accounts.SelectedIndex>=0){e.SuppressKeyPress=true;BeginNoteEdit(accounts.SelectedIndex);}
   if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;RequestSwitch(accounts.SelectedIndex);}
  };
  var recovery=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,Margin=new Padding(4,0,4,0),Padding=new Padding(0,3,0,3)};SetButton(confirm,"确认切换成功",155);SetButton(restore,"恢复切换前账号",185);confirm.Height=restore.Height=32;confirm.Margin=restore.Margin=new Padding(0,0,10,0);recovery.Controls.AddRange(new Control[]{confirm,restore});
  status.Dock=DockStyle.Fill;status.Margin=Padding.Empty;status.ForeColor=Muted;status.TextAlign=ContentAlignment.MiddleLeft;status.AutoEllipsis=true;
  log.Dock=DockStyle.Fill;log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Vertical;log.BackColor=Surface;log.ForeColor=Muted;log.BorderStyle=BorderStyle.None;log.AccessibleName="登录进度";
  var footer=new Panel{Dock=DockStyle.Fill,Margin=new Padding(4,0,4,0)};
  var reminder=new Label{Text="凭据仅存本机    /    切换将重启 Codex",ForeColor=Muted,Dock=DockStyle.Right,Width=330,TextAlign=ContentAlignment.MiddleRight};
  footer.MouseEnter+=(sender,e)=>{if(!resizing)layout.Cursor=Cursors.Default;};
  footer.Controls.Add(status);footer.Controls.Add(reminder);
  layout.Controls.Add(heading,0,0);layout.Controls.Add(listHost,0,2);layout.Controls.Add(recovery,0,4);
  layout.Controls.Add(footer,0,5);layout.Controls.Add(log,0,6);Controls.Add(layout);
  ResizeBegin+=(sender,e)=>{resizing=true;resizeStartHeight=Height;};
  ResizeEnd+=(sender,e)=>{
   resizing=false;
   if(Height!=resizeStartHeight)manualHeight=true;
   FitRows();
  };
  Resize+=(sender,e)=>{if(!fitting&&!resizing&&IsHandleCreated)BeginInvoke((Action)FitRows);};
  layout.MouseDown+=(sender,e)=>{
   dragEdge=ResizeEdge(PointToClient(layout.PointToScreen(e.Location)));
   if(e.Button!=MouseButtons.Left||dragEdge==0)return;
   resizing=true;dragStart=Cursor.Position;dragBounds=Bounds;layout.Capture=true;
  };
  layout.MouseMove+=(sender,e)=>{
   if(dragEdge!=0&&layout.Capture){ResizeWindow(Cursor.Position);return;}
   layout.Cursor=ResizeCursor(ResizeEdge(PointToClient(layout.PointToScreen(e.Location))));
  };
  layout.MouseLeave+=(sender,e)=>{if(!resizing)layout.Cursor=Cursors.Default;};
  layout.MouseUp+=(sender,e)=>{
   if(dragEdge==0)return;
   if(Height!=dragBounds.Height)manualHeight=true;
   dragEdge=0;resizing=false;layout.Capture=false;layout.Cursor=Cursors.Default;FitRows();
  };
  tips.SetToolTip(add,"通过官方登录添加账号，当前账号保持登录。");tips.SetToolTip(refresh,"刷新所有已保存账号的额度，包括搜索结果以外的账号。");tips.SetToolTip(search,"按邮箱、备注或套餐搜索（Ctrl+F）");tips.SetToolTip(confirm,"在 Codex 中核实账号后，清除本次恢复备份。");tips.SetToolTip(restore,"结束 Codex 并恢复到上次切换前的账号。");

  FormClosed+=(sender,e)=>tips.Dispose();
  UpdateSelection();
 }
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);
 int ResizeEdge(Point point){
  if(!ClientRectangle.Contains(point))return 0;
  bool left=point.X<OuterInset-GridHalfGap;
  bool right=point.X>=ClientSize.Width-OuterInset+GridHalfGap;
  bool top=point.Y<OuterInset;
  bool bottom=point.Y>=ClientSize.Height-OuterInset;
  if(top)return point.X<OuterInset?13:point.X>=ClientSize.Width-OuterInset?14:12;
  if(bottom)return point.X<OuterInset?16:point.X>=ClientSize.Width-OuterInset?17:15;
  return left?10:right?11:0;
 }
 static Cursor ResizeCursor(int edge){
  switch(edge){
   case 10:case 11:return Cursors.SizeWE;
   case 12:case 15:return Cursors.SizeNS;
   case 13:case 17:return Cursors.SizeNWSE;
   case 14:case 16:return Cursors.SizeNESW;
   default:return Cursors.Default;
  }
 }
 void ResizeWindow(Point screenPoint){
  int dx=screenPoint.X-dragStart.X,dy=screenPoint.Y-dragStart.Y;
  bool left=dragEdge==10||dragEdge==13||dragEdge==16;
  bool right=dragEdge==11||dragEdge==14||dragEdge==17;
  bool top=dragEdge==12||dragEdge==13||dragEdge==14;
  bool bottom=dragEdge==15||dragEdge==16||dragEdge==17;
  int width=Math.Max(MinimumSize.Width,dragBounds.Width+(right?dx:left?-dx:0));
  int height=Math.Max(MinimumSize.Height,dragBounds.Height+(bottom?dy:top?-dy:0));
  Bounds=new Rectangle(left?dragBounds.Right-width:dragBounds.Left,top?dragBounds.Bottom-height:dragBounds.Top,width,height);
 }
 void FitRows(){
  if(fitting||grid==null||WindowState!=FormWindowState.Normal)return;
  fitting=true;
  try{
   var area=Screen.FromControl(this).WorkingArea;
   int chrome=OuterInset*2+ToolbarHeight+FooterHeight+(int)(layout.RowStyles[4].Height+layout.RowStyles[6].Height);
   int limit=Math.Max(1,(area.Height-chrome-24)/grid.RowHeight);
   MinimumSize=new Size(MinimumSize.Width,chrome+(accounts.Items.Count==0?72:grid.RowHeight));
   PerformLayout();layout.PerformLayout();
   rail.Visible=false;
   rail.Visible=grid.TotalRows>(manualHeight?Math.Max(1,(ClientSize.Height-chrome)/grid.RowHeight):limit);
   int body=grid.TotalRows==0?72:Math.Min(grid.TotalRows,limit)*grid.RowHeight;
   if(!manualHeight)ClientSize=new Size(ClientSize.Width,chrome+body);
   PerformLayout();layout.PerformLayout();
   if(Bottom>area.Bottom)Top=Math.Max(area.Top,area.Bottom-Height);
  }finally{fitting=false;}
 }
 void CaptureAccounts(){allAccounts=accounts.Items.Cast<Login>().ToList();ApplyFilter();}
 void ApplyFilter(){
  EndNoteEdit(false);
  var selected=accounts.SelectedItem as Login;string key=selected==null?null:selected.Key;
  accounts.BeginUpdate();try{accounts.Items.Clear();foreach(var login in allAccounts.Where(a=>a.MatchesQuery(search.Text)))accounts.Items.Add(login);int index=-1;for(int i=0;i<accounts.Items.Count;i++)if(((Login)accounts.Items[i]).Key==key)index=i;accounts.SelectedIndex=index>=0?index:accounts.Items.Count>0?0:-1;}finally{accounts.EndUpdate();}
  hoveredIndex=-1;tips.SetToolTip(grid,"");
  accountCount.Text=search.TextLength==0?allAccounts.Count+" 个工作区":accounts.Items.Count+" / "+allAccounts.Count;UpdateSelection();FitRows();
 }
 void InitializeNoteEditor(){
  noteEditor.Name="noteEditor";
  noteEditor.AccessibleName="编辑工作区备注";
  noteEditor.BackColor=Ink;
  noteEditor.ForeColor=White;
  noteEditor.BorderStyle=BorderStyle.FixedSingle;
  noteEditor.MaxLength=80;
  noteEditor.Visible=false;
  noteEditor.HandleCreated+=(sender,e)=>SendMessage(noteEditor.Handle,0xD3,(IntPtr)3,(IntPtr)((5<<16)|5));
  noteEditor.LostFocus+=(sender,e)=>EndNoteEdit(false);
  noteEditor.KeyDown+=(sender,e)=>{
   if(e.KeyCode!=Keys.Enter&&e.KeyCode!=Keys.Escape)return;
   e.SuppressKeyPress=true;
   EndNoteEdit(e.KeyCode==Keys.Enter);
   grid.Focus();
  };
  grid.Controls.Add(noteEditor);
  grid.ViewportChanged+=(sender,e)=>EndNoteEdit(false);
 }
 void BeginNoteEdit(int index){
  if(busy||index<0)return;
  var login=(Login)accounts.Items[index];
  var bounds=IdentityBounds(grid.SurfaceBounds(index));
  int height=noteEditor.PreferredHeight;
  noteEditor.SetBounds(bounds.X,bounds.Y+(24-height)/2,NoteEditorWidth(login,bounds),height);
  noteEditor.Text=login.Note;
  editingNote=login;
  statusBeforeNote=status.Text;
  status.Text="Enter 保存    /    Esc 取消    /    留空恢复默认名称";
  noteEditor.Visible=true;
  noteEditor.BringToFront();
  noteEditor.Focus();
  noteEditor.SelectAll();
 }
 void EndNoteEdit(bool save){
  var login=editingNote;
  if(login==null)return;
  string value=noteEditor.Text.Trim();
  editingNote=null;
  noteEditor.Hide();
  status.Text=statusBeforeNote;
  if(!save||login.Note==value)return;
  try{
   if(!preview)vault.SetNote(login.Key,value);
   login.Note=value;
   ApplyFilter();
   status.ForeColor=Muted;
   status.Text=ShortcutHint;
  }catch(Exception error){
   ShowError(error);
  }
 }
 bool IsCurrent(Login login){return currentKey!=""&&login.Key==currentKey;}
 bool CanSwitch(Login login){return login!=null&&!busy&&!IsCurrent(login)&&!confirm.Visible;}
 static string Identity(Login login){return WorkspaceName(login)+"  ·  "+login.Email+"  ·  "+login.PlanLabel;}
 async void RequestSwitch(int index){
  if(index<0||index!=accounts.SelectedIndex||!CanSwitch(accounts.SelectedItem as Login))return;
  await Run(SwitchSelected);
 }
 void UpdateSelection(){grid.Invalidate();}
 static string WorkspaceName(Login login) {if(!String.IsNullOrWhiteSpace(login.Note))return login.Note;bool personal=login.PlanLabel.StartsWith("个人");string id=login.AccountId??"";return personal?"个人工作区":"团队工作区 · "+id.Substring(0,Math.Min(8,id.Length));}
 static void SetButton(Button b,string text,int width) {b.Text=text;b.Width=width;b.Height=40;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Margin=new Padding(0,4,12,4);b.BackColor=Surface;b.ForeColor=White;b.Cursor=Cursors.Hand;}
 void DrawAccount(object sender,DrawItemEventArgs e){if(e.Index>=0)DrawCard(e,(Login)accounts.Items[e.Index]);}
 void DrawBrand(Graphics graphics){
  graphics.DrawIcon(Icon,new Rectangle(GridHalfGap,1,34,34));
  using(var font=new Font("Segoe UI",22,FontStyle.Bold,GraphicsUnit.Pixel))
   TextAt(graphics,"Codex Switch",font,new Rectangle(46,0,164,ToolbarControlHeight),White);
  using(var font=new Font("Segoe UI",14,FontStyle.Regular,GraphicsUnit.Pixel))
   TextAt(graphics,"v"+typeof(Window).Assembly.GetName().Version.ToString(3),font,new Rectangle(214,0,82,ToolbarControlHeight),Muted,TextFormatFlags.NoPadding);
 }
 Panel BuildSearchBox(){
  var box=new Panel{BackColor=Ink,Size=new Size(260,ToolbarControlHeight)};
  var clear=new DarkButton{DrawGlyph=DrawCross,AccessibleName="清空搜索",TabStop=false,Visible=false};
  search.BorderStyle=BorderStyle.None;
  search.BackColor=Surface;
  search.ForeColor=White;
  search.AccessibleName="搜索邮箱、备注或套餐";
  Action arrange=()=>{
   const int inputLeft=36;
   int reserved=search.TextLength>0?36:10;
   search.SetBounds(inputLeft,(box.Height-search.PreferredHeight)/2,Math.Max(1,box.Width-inputLeft-reserved),search.PreferredHeight);
   clear.SetBounds(box.Width-34,5,29,box.Height-10);
  };
  box.Paint+=(sender,e)=>{
   e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
   PanelFill(e.Graphics,box.ClientRectangle,Surface,search.Focused?Lime:Line);
   DrawMagnifier(e.Graphics,new Point(19,box.Height/2),Muted);
  };
  box.Resize+=(sender,e)=>arrange();
  box.Click+=(sender,e)=>search.Focus();
  search.Enter+=(sender,e)=>box.Invalidate();
  search.Leave+=(sender,e)=>box.Invalidate();
  search.TextChanged+=(sender,e)=>{clear.Visible=search.TextLength>0;arrange();ApplyFilter();};
  search.KeyDown+=(sender,e)=>{if(e.KeyCode==Keys.Escape){search.Clear();e.SuppressKeyPress=true;}};
  clear.Click+=(sender,e)=>{search.Clear();search.Focus();};
  KeyPreview=true;
  KeyDown+=(sender,e)=>{if(e.Control&&e.KeyCode==Keys.F){search.Focus();search.SelectAll();e.SuppressKeyPress=true;}};
  box.Controls.AddRange(new Control[]{search,clear});
  arrange();
  tips.SetToolTip(clear,"清空搜索（Esc）");
  return box;
 }
 static void DrawMagnifier(Graphics graphics,Point center,Color color){
  using(var pen=new Pen(color,1.6f)){
   graphics.DrawEllipse(pen,center.X-7,center.Y-7,11,11);
   graphics.DrawLine(pen,center.X+2,center.Y+2,center.X+7,center.Y+7);
  }
 }
 static void DrawMinus(Graphics graphics,Point center,Color color){
  using(var pen=new Pen(color,1.7f))graphics.DrawLine(pen,center.X-6,center.Y,center.X+6,center.Y);
 }
 static void DrawCross(Graphics graphics,Point center,Color color){
  using(var pen=new Pen(color,1.7f)){
   graphics.DrawLine(pen,center.X-5,center.Y-5,center.X+5,center.Y+5);
   graphics.DrawLine(pen,center.X+5,center.Y-5,center.X-5,center.Y+5);
  }
 }
 class DarkButton:Button {
  public Action<Graphics,Point,Color> DrawGlyph;
  public bool Primary,Danger;bool hover,pressed;
  public DarkButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);}
  protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
  protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
  protected override void OnMouseDown(MouseEventArgs e){pressed=true;Invalidate();base.OnMouseDown(e);}
  protected override void OnMouseUp(MouseEventArgs e){pressed=false;Invalidate();base.OnMouseUp(e);}
  protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter){pressed=true;Invalidate();}base.OnKeyDown(e);}
  protected override void OnKeyUp(KeyEventArgs e){pressed=false;Invalidate();base.OnKeyUp(e);}
  protected override void OnEnabledChanged(EventArgs e){Cursor=Enabled?Cursors.Hand:Cursors.Default;pressed=false;base.OnEnabledChanged(e);Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   var graphics=e.Graphics;
   graphics.SmoothingMode=SmoothingMode.AntiAlias;
   graphics.Clear(Parent==null?Ink:Parent.BackColor);
   var rect=new Rectangle(0,0,Width,Height);
   Color background=Primary&&Enabled?Lime:Surface;
   if(Enabled&&(pressed||hover))
    background=Danger?Color.FromArgb(139,46,51):Primary?Color.FromArgb(225,255,149):Color.FromArgb(42,48,49);
   Color foreground=Enabled?(Primary?Ink:White):Muted;
   PanelFill(graphics,rect,background,Focused&&ShowFocusCues?Lime:Primary&&Enabled?background:Line);
   if(DrawGlyph!=null){
    DrawGlyph(graphics,new Point(rect.Width/2,rect.Height/2),foreground);
    return;
   }
   using(var font=new Font(Font,Primary?FontStyle.Bold:FontStyle.Regular))
    TextAt(graphics,Text,font,Rectangle.Inflate(rect,-6,-6),foreground,TextFormatFlags.HorizontalCenter|TextFormatFlags.NoPadding);
  }
 }
}
