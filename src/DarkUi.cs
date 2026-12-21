using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;

partial class Window {
 // ---------- window chrome (borderless frame with its own caption) ----------
 Panel host;
 Panel logHost;
 internal bool Reopen;
 readonly DarkButton language = new DarkButton();
 CaptionButton minButton, maxButton, closeButton;
 Icon captionIcon;
 bool windowActive = true;
 int CaptionHeight { get { return Theme.S(46); } }

 const int WM_NCHITTEST = 0x0084, WM_GETMINMAXINFO = 0x0024, WM_NCLBUTTONDBLCLK = 0x00A3;
 const int HTCLIENT = 1, HTCAPTION = 2, HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14, HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;
 [StructLayout(LayoutKind.Sequential)] struct NativeRect { public int Left, Top, Right, Bottom; }
 [StructLayout(LayoutKind.Sequential)] struct MonitorInfo { public int Size; public NativeRect Monitor; public NativeRect Work; public int Flags; }
 [StructLayout(LayoutKind.Sequential)] struct MinMaxInfo { public Point Reserved; public Point MaxSize; public Point MaxPosition; public Point MinTrackSize; public Point MaxTrackSize; }
 [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr hwnd, int flags);
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

 // Borderless window: the frame, caption and resize edges are painted and hit-tested here.
 protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ClassStyle |= 0x00020000; return p; } }

 protected override void WndProc(ref Message m) {
  if (m.Msg == WM_NCLBUTTONDBLCLK) {
   if ((int)m.WParam == HTCAPTION) { ToggleMaximized(); m.Result = IntPtr.Zero; return; }
  }
  if (m.Msg == WM_GETMINMAXINFO) {
   base.WndProc(ref m);
   IntPtr monitor = MonitorFromWindow(Handle, 2);
   if (monitor != IntPtr.Zero) {
    var info = new MonitorInfo(); info.Size = Marshal.SizeOf(typeof(MonitorInfo));
    if (GetMonitorInfo(monitor, ref info)) {
     var mmi = (MinMaxInfo)Marshal.PtrToStructure(m.LParam, typeof(MinMaxInfo));
     mmi.MaxPosition = new Point(info.Work.Left - info.Monitor.Left, info.Work.Top - info.Monitor.Top);
     mmi.MaxSize = new Point(info.Work.Right - info.Work.Left, info.Work.Bottom - info.Work.Top);
     Marshal.StructureToPtr(mmi, m.LParam, false);
    }
   }
   return;
  }
  if (m.Msg == WM_NCHITTEST) {
   base.WndProc(ref m);
   if ((int)m.Result == HTCLIENT) {
    long raw = m.LParam.ToInt64();
    Point p = PointToClient(new Point((short)(raw & 0xFFFF), (short)((raw >> 16) & 0xFFFF)));
    int edge = Theme.S(6), w = ClientSize.Width, h = ClientSize.Height;
    bool left = p.X < edge, right = p.X >= w - edge, top = p.Y < edge, bottom = p.Y >= h - edge;
    if (WindowState != FormWindowState.Maximized) {
     if (top && left) { m.Result = (IntPtr)HTTOPLEFT; return; }
     if (top && right) { m.Result = (IntPtr)HTTOPRIGHT; return; }
     if (bottom && left) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
     if (bottom && right) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
     if (left) { m.Result = (IntPtr)HTLEFT; return; }
     if (right) { m.Result = (IntPtr)HTRIGHT; return; }
     if (top) { m.Result = (IntPtr)HTTOP; return; }
     if (bottom) { m.Result = (IntPtr)HTBOTTOM; return; }
    }
    if(language.Bounds.Contains(p))return;
    if (p.Y >= 0 && p.Y < CaptionHeight) { m.Result = (IntPtr)HTCAPTION; return; }
   }
   return;
  }
  base.WndProc(ref m);
 }
 [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

 void ToggleMaximized() {
  WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
  OnResize(EventArgs.Empty);
 }

 protected override void OnResize(EventArgs e) {
  base.OnResize(e);
  if (host == null) return;
  int ch = CaptionHeight, edge = Theme.S(6);
  // Inset the content so the outermost pixels belong to the window itself and stay draggable.
  host.SetBounds(edge, ch, ClientSize.Width - edge * 2, Math.Max(0, ClientSize.Height - ch - edge));
  int bw = Theme.S(46);
  closeButton.SetBounds(ClientSize.Width - bw, 0, bw, ch);
  maxButton.SetBounds(ClientSize.Width - bw * 2, 0, bw, ch);
  language.SetBounds(ClientSize.Width-bw*3-Theme.S(100),Theme.S(7),Theme.S(90),Theme.S(32));
  minButton.SetBounds(ClientSize.Width - bw * 3, 0, bw, ch);
  maxButton.Maximized = WindowState == FormWindowState.Maximized;
  Invalidate();
 }
 protected override void OnActivated(EventArgs e) { base.OnActivated(e); windowActive = true; Invalidate(); }
 protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); windowActive = false; Invalidate(); }

 protected override void OnPaint(PaintEventArgs e) {
  base.OnPaint(e);
  var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
  int ch = CaptionHeight, w = ClientSize.Width;
  using (var brush = new SolidBrush(Theme.Surface)) g.FillRectangle(brush, 0, 0, w, ch);
  using (var pen = new Pen(Theme.LineSoft)) g.DrawLine(pen, 0, ch - 1, w, ch - 1);
  int size = Theme.S(20);
  if (captionIcon != null) g.DrawIcon(captionIcon, new Rectangle(Theme.S(16), (ch - size) / 2, size, size));
  var titleRect = new Rectangle(Theme.S(46), 0, Theme.S(360), ch);
  Theme.TextAt(g, "Codex Switch Plus", Theme.Ui(13, FontStyle.Regular), titleRect, windowActive ? Theme.Muted : Theme.Dim, TextFormatFlags.Left);
  int titleWidth = TextRenderer.MeasureText(g, "Codex Switch Plus", Theme.Ui(13, FontStyle.Regular), new Size(Theme.S(360), ch), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
  Theme.TextAt(g, Lang.T("账号管理"), Theme.Ui(13, FontStyle.Regular), new Rectangle(Theme.S(46) + titleWidth + Theme.S(14), 0, Theme.S(200), ch), Theme.Dim, TextFormatFlags.Left);
  if (WindowState != FormWindowState.Maximized) Theme.Stroke(g, new Rectangle(0, 0, w - 1, ClientSize.Height - 1), 0, Theme.Line, 1);
 }

 void ApplyFrameStyle() {
  try { int round = 2; DwmSetWindowAttribute(Handle, 33, ref round, 4); } catch { }
  try { int dark = 1; DwmSetWindowAttribute(Handle, 20, ref dark, 4); } catch { }
  try { int border = ColorTranslator.ToWin32(Theme.Line); DwmSetWindowAttribute(Handle, 34, ref border, 4); } catch { }
 }

 // ---------- layout ----------
 readonly Label selectedTitle = new Label(), selectedDetail = new Label();
 readonly TextBox search = new TextBox();
 readonly Label accountCount = new Label();
 readonly Label restart = new Label();
 AccountGrid grid;
 int hoveredIndex = -1; bool hoveredMenu;
 ContextMenuStrip rowMenu;
 readonly ToolTip tips = new ToolTip { AutoPopDelay = 7000, InitialDelay = 400, ReshowDelay = 150 };
 List<Login> allAccounts = new List<Login>();
 string currentKey = "";

 void BuildInterface() {
  using (var probe = CreateGraphics()) Theme.Scale = Math.Max(1f, probe.DpiX / 96f);
  try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
  captionIcon = Icon == null ? null : new Icon(Icon, new Size(Theme.S(20), Theme.S(20)));
  Text = Lang.T("Codex Switch Plus · 账号管理") + (preview ? Lang.T(" · 预览") : "");
  Font = Theme.Ui(13, FontStyle.Regular); BackColor = Theme.Ink; ForeColor = Theme.Text;
  FormBorderStyle = FormBorderStyle.None; DoubleBuffered = true; KeyPreview = true;
  SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
  ClientSize = new Size(Theme.S(1000), Theme.S(650));
  MinimumSize = new Size(Theme.S(900), Theme.S(580));
  StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None;
  // Center on the monitor that holds the cursor; WinForms' CenterScreen misplaces on high DPI.
  var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
  int startX = workArea.Left + Math.Max(0, (workArea.Width - Width) / 2), startY = workArea.Top + Math.Max(0, (workArea.Height - Height) / 2);
  Location = new Point(startX, startY);

  host = new SurfacePanel { BackColor = Theme.Ink };
  Controls.Add(host);
  minButton = new CaptionButton { Kind = CaptionButton.Glyph.Minimize };
  maxButton = new CaptionButton { Kind = CaptionButton.Glyph.Maximize };
  closeButton = new CaptionButton { Kind = CaptionButton.Glyph.Close };
  minButton.Click += (s, e) => WindowState = FormWindowState.Minimized;
  maxButton.Click += (s, e) => ToggleMaximized();
  closeButton.Click += (s, e) => Close();
  SetButton(language, Lang.English ? "简体中文" : "English", 90);
  language.AccessibleName="Language / 语言";
  language.Click+=(s,e)=>{
   if(busy)return;
   try { Lang.Toggle(preview); }
   catch(Exception) { ShowError(new Exception(Lang.English?"Cannot save language preference.":"无法保存语言偏好。")); return; }
   Reopen=true;
   Close();
  };
  Controls.AddRange(new Control[] { language, minButton, maxButton, closeButton });

  layout.Dock = DockStyle.Fill;
  layout.Padding = new Padding(Theme.S(16), Theme.S(6), Theme.S(16), Theme.S(8));
  layout.ColumnCount = 1; layout.RowCount = 8;
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(74)));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
  layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(98)));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(42)));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(26)));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(58)));
  layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));

  // header: title + count on the left, search and actions on the right
  var heading = new SurfacePanel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Theme.Ink };
  heading.Paint += (s, e) => {
   var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
   Theme.TextAt(g, Lang.T("工作区"), Theme.Ui(22, FontStyle.Bold), new Rectangle(0, Theme.S(8), Theme.S(200), Theme.S(34)), Theme.Text, TextFormatFlags.Left);
  };
  accountCount.ForeColor = Theme.Muted; accountCount.BackColor = Theme.Ink; accountCount.AutoSize = false; accountCount.Font = Theme.Ui(12.5f, FontStyle.Regular);
  accountCount.SetBounds(0, Theme.S(44), Theme.S(180), Theme.S(22));
  heading.Controls.Add(accountCount);

  var searchBox = new SurfacePanel { BackColor = Theme.Surface, Height = Theme.S(40) };
  searchBox.Paint += (s, e) => {
   var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
   var box = new Rectangle(0, 0, searchBox.Width - 1, searchBox.Height - 1);
   Theme.Fill(g, box, Theme.S(10), Theme.Surface);
   Theme.Stroke(g, box, Theme.S(10), search.ContainsFocus ? Theme.Accent : Theme.Line, search.ContainsFocus ? 1.5f : 1f);
   int r = Theme.S(5), cx = Theme.S(20), cy = searchBox.Height / 2 - Theme.S(1);
   using (var pen = new Pen(search.ContainsFocus ? Theme.Accent : Theme.Dim, Theme.SF(1.6f))) {
    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
    g.DrawLine(pen, cx + (int)(r * 0.75), cy + (int)(r * 0.75), cx + (int)(r * 1.9), cy + (int)(r * 1.9));
   }
  };
  search.BorderStyle = BorderStyle.None; search.BackColor = Theme.Surface; search.ForeColor = Theme.Text; search.Font = Theme.Ui(13.5f, FontStyle.Regular);
  search.AccessibleName = Lang.T("搜索邮箱或备注");
  search.Enter += (s, e) => searchBox.Invalidate(); search.Leave += (s, e) => searchBox.Invalidate();
  var placeholder = new Label { Text = Lang.T("搜索邮箱、备注或套餐"), ForeColor = Theme.Dim, BackColor = Theme.Surface, Font = Theme.Ui(13.5f, FontStyle.Regular), AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.IBeam };
  placeholder.Click += (s, e) => search.Focus();
  var clear = new DarkButton { Text = "×", TabStop = false, Quiet = true };
  clear.Click += (s, e) => { search.Clear(); search.Focus(); };
  searchBox.Controls.AddRange(new Control[] { search, placeholder, clear });
  placeholder.BringToFront(); clear.BringToFront();
  searchBox.Resize += (s, e) => {
   int h = searchBox.Height;
   int textTop = (h - Theme.S(24)) / 2;
   search.SetBounds(Theme.S(38), textTop, Math.Max(Theme.S(60), searchBox.Width - Theme.S(38) - Theme.S(40)), Theme.S(24));
   placeholder.SetBounds(Theme.S(38), textTop, Math.Max(Theme.S(60), searchBox.Width - Theme.S(78)), Theme.S(24));
   clear.SetBounds(searchBox.Width - Theme.S(34), (h - Theme.S(26)) / 2, Theme.S(26), Theme.S(26));
  };
  search.TextChanged += (s, e) => { placeholder.Visible = search.TextLength == 0; };
  clear.Visible = false; clear.AccessibleName = Lang.T("清空搜索");
  search.TextChanged += (s, e) => { clear.Visible = search.TextLength > 0; if (clear.Visible) clear.BringToFront(); ApplyFilter(); };
  search.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) { search.Clear(); e.SuppressKeyPress = true; } };
  KeyDown += (s, e) => { if (e.Control && e.KeyCode == Keys.F) { search.Focus(); search.SelectAll(); e.SuppressKeyPress = true; } };
  heading.Controls.Add(searchBox);
  ((DarkButton)add).Primary = true; SetButton(add, Lang.T("＋  添加账号"), 134); SetButton(refresh, Lang.T("↻  刷新额度"), 134);
  heading.Controls.Add(add); heading.Controls.Add(refresh);
  // WinForms puts the first-added child on top, so keep the count label behind the search box.
  accountCount.SendToBack();
  heading.Resize += (s, e) => {
   int top = Theme.S(20), height = Theme.S(40), gap = Theme.S(10);
   refresh.SetBounds(heading.Width - Theme.S(134), top, Theme.S(134), height);
   add.SetBounds(refresh.Left - gap - Theme.S(134), top, Theme.S(134), height);
   searchBox.SetBounds(Theme.S(196), top, Math.Max(Theme.S(200), add.Left - Theme.S(16) - Theme.S(196)), height);
  };

  // account list
  accounts.Dock = DockStyle.Fill; accounts.BorderStyle = BorderStyle.None; accounts.BackColor = Theme.Ink; accounts.ForeColor = Theme.Text;
  accounts.DrawMode = DrawMode.OwnerDrawFixed; accounts.ItemHeight = Theme.S(108); accounts.IntegralHeight = false; accounts.Visible = false;
  accounts.AccessibleName = Lang.T("账号和工作区列表"); accounts.DrawItem += DrawAccount;
  var listHost = new SurfacePanel { Dock = DockStyle.Fill, BackColor = Theme.Ink, Margin = Padding.Empty };
  grid = new AccountGrid(accounts, DrawAccount) { Dock = DockStyle.Fill };
  var rail = new ScrollRail(grid) { Dock = DockStyle.Right };
  listHost.Controls.Add(accounts); listHost.Controls.Add(grid); listHost.Controls.Add(rail);
  accounts.SelectedIndexChanged += (s, e) => UpdateSelection();
  accounts.Resize += (s, e) => { accounts.Invalidate(); if (grid != null) grid.Invalidate(); };
  rowMenu = new ContextMenuStrip { BackColor = Theme.Surface, ForeColor = Theme.Text, Renderer = new ToolStripProfessionalRenderer(new MenuColors()) };
  rowMenu.Items.Add(Lang.T("修改账号备注"), null, (s, e) => note.PerformClick());
  rowMenu.Items.Add(Lang.T("复制额度摘要"), null, (s,e) => {
   var login=accounts.SelectedItem as Login;
   if(login==null)return;
   var summary=QuotaSummary.CopyText(login.Quota);
   if(summary.Length==0){status.Text=Lang.T("没有可复制的额度，请先刷新。");return;}
   try{Clipboard.SetText(summary);status.Text=Lang.T("已复制额度摘要（不含账号信息）。");}
   catch(System.Runtime.InteropServices.ExternalException){status.Text=Lang.T("剪贴板正忙，请稍后重试。");}
  });
  StyleMenu(rowMenu);
  grid.MouseMove += (s, e) => {
   int i = grid.IndexFromPoint(e.Location); bool menuHover = i >= 0 && grid.MenuBounds(i).Contains(e.Location);
   if (i != hoveredIndex || menuHover != hoveredMenu) { hoveredIndex = i; hoveredMenu = menuHover; accounts.Invalidate(); grid.Invalidate(); }
   grid.Cursor = menuHover ? Cursors.Hand : Cursors.Default;
  };
  grid.MouseLeave += (s, e) => { hoveredIndex = -1; hoveredMenu = false; accounts.Invalidate(); grid.Invalidate(); };
  grid.MouseUp += (s, e) => {
   int index = grid.IndexFromPoint(e.Location); if (index < 0) return;
   if (e.Button != MouseButtons.Right && !grid.MenuBounds(index).Contains(e.Location)) return;
   accounts.SelectedIndex = index; rowMenu.Items[0].Enabled = note.Enabled; rowMenu.Show(grid, e.Location, ToolStripDropDownDirection.BelowLeft);
  };
  grid.KeyDown += (s, e) => {
   if (accounts.SelectedIndex >= 0 && (e.KeyCode == Keys.Apps || (e.Shift && e.KeyCode == Keys.F10))) {
    var card = grid.CardBounds(accounts.SelectedIndex);
    rowMenu.Items[0].Enabled = note.Enabled;
    rowMenu.Show(grid, new Point(card.Right - Theme.S(20), card.Bottom), ToolStripDropDownDirection.BelowLeft); e.SuppressKeyPress = true;
   }
  };

  // dock: selected account and the switch action
  var dock = new SurfacePanel { Dock = DockStyle.Fill, Padding = new Padding(Theme.S(22)), Margin = new Padding(0, Theme.S(8), 0, Theme.S(6)) };
  dock.Paint += (s, e) => {
   e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
   var box = new Rectangle(0, Theme.S(4), dock.Width - 1, dock.Height - Theme.S(9));
   Theme.Fill(e.Graphics, box, Theme.S(14), Theme.Surface);
   Theme.Stroke(e.Graphics, box, Theme.S(14), Theme.LineSoft, 1);
  };
  selectedTitle.Font = Theme.Ui(16.5f, FontStyle.Bold); selectedTitle.ForeColor = Theme.Text; selectedTitle.AutoEllipsis = true; selectedTitle.BackColor = Theme.Surface;
  selectedDetail.ForeColor = Theme.Muted; selectedDetail.AutoEllipsis = true; selectedDetail.BackColor = Theme.Surface; selectedDetail.Font = Theme.Ui(12.5f, FontStyle.Regular);
  SetButton(change, Lang.T("⇄  切换至此账号"), 250); ((DarkButton)change).Primary = true;
  restart.Text = Lang.T("切换将重新启动 Codex"); restart.ForeColor = Theme.Dim; restart.BackColor = Theme.Surface; restart.TextAlign = ContentAlignment.MiddleCenter; restart.Font = Theme.Ui(12, FontStyle.Regular);
  dock.Controls.AddRange(new Control[] { change, restart, selectedTitle, selectedDetail });
  dock.Resize += (s, e) => {
   int buttonWidth = Theme.S(250), left = Math.Max(Theme.S(120), dock.Width - buttonWidth - Theme.S(64));
   selectedTitle.SetBounds(Theme.S(24), Theme.S(16), left, Theme.S(28));
   selectedDetail.SetBounds(Theme.S(24), Theme.S(47), left, Theme.S(22));
   change.SetBounds(dock.Width - buttonWidth - Theme.S(24), Theme.S(13), buttonWidth, Theme.S(40));
   restart.SetBounds(dock.Width - buttonWidth - Theme.S(24), Theme.S(56), buttonWidth, Theme.S(22));
  };

  var recovery = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty, Padding = new Padding(0, Theme.S(3), 0, Theme.S(3)) };
  SetButton(confirm, Lang.T("确认切换成功"), 156); SetButton(restore, Lang.T("恢复切换前账号"), 186);
  confirm.Height = restore.Height = Theme.S(34); confirm.Margin = restore.Margin = new Padding(0, 0, Theme.S(10), 0);
  recovery.Controls.AddRange(new Control[] { confirm, restore });

  status.Dock = DockStyle.Fill; status.Margin = Padding.Empty; status.ForeColor = Theme.Muted; status.TextAlign = ContentAlignment.MiddleLeft; status.AutoEllipsis = true; status.Font = Theme.Ui(12.5f, FontStyle.Regular);

  logHost = new SurfacePanel { Dock = DockStyle.Fill, Margin = new Padding(0, Theme.S(4), 0, 0) };
  logHost.Paint += (s, e) => {
   e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
   var box = new Rectangle(0, 0, logHost.Width - 1, logHost.Height - 1);
   Theme.Fill(e.Graphics, box, Theme.S(10), Theme.Surface);
   Theme.Stroke(e.Graphics, box, Theme.S(10), Theme.LineSoft, 1);
  };
  log.Multiline = true; log.ReadOnly = true; log.ScrollBars = ScrollBars.None; log.BackColor = Theme.Surface; log.ForeColor = Theme.Muted; log.BorderStyle = BorderStyle.None;
  log.Font = Theme.Ui(12.5f, FontStyle.Regular); log.AccessibleName = Lang.T("登录进度");
  log.TextChanged += (s, e) => { log.SelectionStart = log.TextLength; log.ScrollToCaret(); };
  logHost.Controls.Add(log);
  logHost.Resize += (s, e) => log.SetBounds(Theme.S(14), Theme.S(8), Math.Max(Theme.S(60), logHost.Width - Theme.S(28)), Math.Max(Theme.S(20), logHost.Height - Theme.S(16)));

  layout.Controls.Add(heading, 0, 0);
  layout.Controls.Add(listHost, 0, 2);
  layout.Controls.Add(dock, 0, 3);
  layout.Controls.Add(recovery, 0, 4);
  layout.Controls.Add(status, 0, 5);
  layout.Controls.Add(logHost, 0, 6);
  host.Controls.Add(layout);

  tips.SetToolTip(add, Lang.T("通过官方登录添加账号，当前账号保持登录。"));
  tips.SetToolTip(refresh, Lang.T("刷新所有已保存账号的额度，包括搜索结果以外的账号。"));
  tips.SetToolTip(clear, Lang.T("清空搜索（Esc）"));
  tips.SetToolTip(search, Lang.T("按邮箱、备注或套餐搜索（Ctrl+F）"));
  tips.SetToolTip(confirm, Lang.T("在 Codex 中核实账号后，清除本次恢复备份。"));
  tips.SetToolTip(restore, Lang.T("结束 Codex 并恢复到上次切换前的账号。"));
  HandleCreated += (s, e) => ApplyFrameStyle();
  FormClosed += (s, e) => { tips.Dispose(); rowMenu.Dispose(); };
  OnResize(EventArgs.Empty);
  UpdateSelection();
 }

 void CaptureAccounts() { allAccounts = accounts.Items.Cast<Login>().ToList(); ApplyFilter(); }
 void ApplyFilter() {
  var selected = accounts.SelectedItem as Login; string key = selected == null ? null : selected.Key;
  accounts.BeginUpdate();
  try {
   accounts.Items.Clear();
   foreach (var login in allAccounts.Where(a => a.MatchesQuery(search.Text))) accounts.Items.Add(login);
   int index = -1;
   for (int i = 0; i < accounts.Items.Count; i++) if (((Login)accounts.Items[i]).Key == key) index = i;
   accounts.SelectedIndex = index >= 0 ? index : accounts.Items.Count > 0 ? 0 : -1;
  } finally { accounts.EndUpdate(); }
  accountCount.Text = search.TextLength == 0 ? allAccounts.Count + Lang.T(" 个工作区") : accounts.Items.Count + " / " + allAccounts.Count + Lang.T(" 个匹配");
  UpdateSelection();
 }
 void UpdateSelection() {
  var login = accounts.SelectedItem as Login;
  bool live = login != null && !String.IsNullOrEmpty(currentKey) && login.Key == currentKey;
  change.Enabled = !busy && login != null && !live;
  change.Text = busy ? Lang.T("请稍候…") : live ? Lang.T("正在使用") : login == null ? Lang.T("请选择账号") : Lang.T("⇄  切换至此账号");
  restart.Text = busy ? Lang.T("当前操作完成后即可继续") : live ? Lang.T("此账号正在使用，无需切换") : Lang.T("切换将重新启动 Codex");
  selectedTitle.Text = login == null ? (search.TextLength > 0 ? Lang.T("没有匹配的账号") : Lang.T("选择一个账号")) : (live ? Lang.T("正在使用： ") : Lang.T("将切换至： ")) + login.Email;
  selectedDetail.Text = login == null ? (search.TextLength > 0 ? Lang.T("试试其他邮箱、备注或套餐，按 Esc 清空搜索。") : Lang.T("添加账号后，在列表中选择工作区。")) : WorkspaceName(login) + "  ·  " + login.PlanLabel;
  accounts.Invalidate(); if (grid != null) grid.Invalidate();
 }
 internal void HideSearchInputForSnapshot() { search.Visible = false; }
 static string WorkspaceName(Login login) {
  if (!String.IsNullOrWhiteSpace(login.Note)) return login.Note;
  string label=(login.Plan??"").Trim().ToLowerInvariant().Replace("-","_");
  bool org=label.Contains("enterprise")||label.Contains("business")||label=="team"||label=="edu";
  if(!org && (label.Contains("plus")||new[]{"free","pro","self_serve_pro","prolite","pro_lite","self_serve_prolite","self_serve_pro_lite"}.Contains(label)))return Lang.T("个人工作区");
  string id=login.AccountId??"";
  string kind=org?Lang.T("团队工作区"):(Lang.English?"Workspace":"工作区");
  return id.Length==0?kind:kind+" · "+id.Substring(0,Math.Min(8,id.Length));
 }
 static void SetButton(Button b, string text, int width) {
  b.Text = text; b.Width = Theme.S(width); b.Height = Theme.S(40); b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
  b.Margin = new Padding(0, Theme.S(4), Theme.S(12), Theme.S(4)); b.BackColor = Theme.Surface; b.ForeColor = Theme.Text; b.Cursor = Cursors.Hand;
  b.Font = Theme.Ui(13.5f, FontStyle.Regular);
 }

 void DrawAccount(object sender, DrawItemEventArgs e) { if (e.Index >= 0) DrawCard(e, (Login)accounts.Items[e.Index]); }

 void DrawQuota(Graphics g, QuotaDisplay q, string raw, Rectangle r) {
  if (q == null) {
   Theme.TextAt(g, Lang.T("其他额度窗口"), Theme.Ui(12.5f, FontStyle.Regular), new Rectangle(r.X, r.Y, r.Width, Theme.S(22)), Theme.Muted, TextFormatFlags.Left);
   Theme.TextAt(g, Lang.T("服务未提供"), Theme.Ui(12.5f, FontStyle.Regular), new Rectangle(r.X, r.Y + Theme.S(26), r.Width, Theme.S(22)), Theme.Dim, TextFormatFlags.Left);
   return;
  }
  bool low = q.Remaining < 15;
  Color value = low ? Theme.Amber : Theme.Text;
  Theme.TextAt(g, Lang.WindowName(q.Label), Theme.Ui(12.5f, FontStyle.Regular), new Rectangle(r.X, r.Y, r.Width - Theme.S(74), Theme.S(24)), Theme.Muted, TextFormatFlags.Left);
  Theme.TextAt(g, q.Remaining.ToString("0.#") + "%", Theme.Latin(18, FontStyle.Bold), new Rectangle(r.Right - Theme.S(76), r.Y - Theme.S(2), Theme.S(76), Theme.S(26)), value, TextFormatFlags.Right);
  Theme.Bar(g, new Rectangle(r.X, r.Y + Theme.S(28), r.Width, Theme.S(6)), q.Remaining / 100.0, Theme.LineSoft, low ? Theme.Amber : Theme.Accent);
  Theme.TextAt(g, Lang.Reset(q.Reset), Theme.Ui(12, FontStyle.Regular), new Rectangle(r.X, r.Y + Theme.S(40), r.Width, Theme.S(22)), Theme.Dim, TextFormatFlags.Left);
 }
}

class SurfacePanel : Panel {
 public SurfacePanel() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true); DoubleBuffered = true; }
}

class CaptionButton : Control {
 public enum Glyph { Minimize, Maximize, Close }
 public Glyph Kind;
 public bool Maximized;
 bool hover, pressed;
 public CaptionButton() {
  SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
  TabStop = false; Cursor = Cursors.Default;
 }
 protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
 protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
 protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
 protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
 protected override void OnPaint(PaintEventArgs e) {
  var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
  g.Clear(Theme.Surface);
  bool close = Kind == Glyph.Close;
  if (hover || pressed) { using (var brush = new SolidBrush(close ? (pressed ? Theme.Mix(Theme.Danger, Color.Black, 0.25) : Theme.Danger) : (pressed ? Theme.SurfaceHi : Theme.Mix(Theme.Surface, Theme.SurfaceHi, 0.75)))) g.FillRectangle(brush, ClientRectangle); }
  Color ink = close && hover ? Color.White : (hover ? Theme.Text : Theme.Muted);
  int cx = Width / 2, cy = Height / 2, a = Theme.S(5);
  using (var pen = new Pen(ink, Theme.SF(1.3f))) {
   if (Kind == Glyph.Minimize) g.DrawLine(pen, cx - a, cy, cx + a, cy);
   else if (Kind == Glyph.Close) { g.DrawLine(pen, cx - a, cy - a, cx + a, cy + a); g.DrawLine(pen, cx + a, cy - a, cx - a, cy + a); }
   else if (Maximized) {
    g.DrawRectangle(pen, cx - a, cy - a + Theme.S(2), a * 2 - Theme.S(2), a * 2 - Theme.S(2));
    g.DrawLine(pen, cx - a + Theme.S(2), cy - a, cx + a, cy - a); g.DrawLine(pen, cx + a, cy - a, cx + a, cy + a - Theme.S(2));
   } else g.DrawRectangle(pen, cx - a, cy - a, a * 2, a * 2);
  }
 }
}

class DarkButton : Button {
 public bool Primary, Quiet;
 bool hover, pressed;
 public DarkButton() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
 protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
 protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
 protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
 protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
 protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { pressed = true; Invalidate(); } base.OnKeyDown(e); }
 protected override void OnKeyUp(KeyEventArgs e) { pressed = false; Invalidate(); base.OnKeyUp(e); }
 protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; pressed = false; base.OnEnabledChanged(e); Invalidate(); }
 protected override void OnPaint(PaintEventArgs e) {
  var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
  g.Clear(BackColor);
  int radius = Quiet ? Theme.S(7) : Theme.S(10);
  var rect = new Rectangle(0, 0, Width - 1, Height - 1);
  Color bg, border, ink;
  if (!Enabled) { bg = Primary ? Theme.Surface : Theme.Surface; border = Theme.LineSoft; ink = Theme.Dim; }
  else if (Primary) { bg = pressed ? Theme.AccentLo : hover ? Theme.AccentHi : Theme.Accent; border = bg; ink = Theme.OnAccent; }
  else if (Quiet) { bg = pressed ? Theme.LineSoft : hover ? Theme.SurfaceHi : Theme.Surface; border = bg; ink = hover ? Theme.Text : Theme.Muted; }
  else { bg = pressed ? Theme.Surface : hover ? Theme.SurfaceHi : Theme.Surface; border = hover ? Theme.Mix(Theme.Line, Theme.Accent, 0.55) : Theme.Line; ink = Theme.Text; }
  Theme.Fill(g, rect, radius, bg);
  if (border != bg) Theme.Stroke(g, rect, radius, border, 1);
  using (var font = new Font(Font, Primary ? FontStyle.Bold : FontStyle.Regular))
   Theme.TextAt(g, Text, font, rect, ink, TextFormatFlags.HorizontalCenter);
  if (Focused && ShowFocusCues) Theme.Stroke(g, Rectangle.Inflate(rect, -Theme.S(4), -Theme.S(4)), Math.Max(2, radius - Theme.S(4)), Primary && Enabled ? Theme.OnAccent : Theme.Accent, 1);
 }
}
