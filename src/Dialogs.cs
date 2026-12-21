using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Window {
 void StyleMenu(ContextMenuStrip menu) {
  menu.Font = Theme.Ui(13, FontStyle.Regular); menu.BackColor = Theme.Surface; menu.ForeColor = Theme.Text;
  menu.Renderer = new ToolStripProfessionalRenderer(new MenuColors()); menu.ShowCheckMargin = false; menu.ShowImageMargin = false;
  menu.Padding = new Padding(Theme.S(6));
  foreach (ToolStripItem item in menu.Items) { item.AutoSize = false; item.Size = new Size(Theme.S(200), Theme.S(36)); item.Padding = new Padding(Theme.S(10), 0, Theme.S(10), 0); }
 }

 Form CreateNoteDialog(Login login) {
  var dialog = NewDialog(Lang.T("修改账号备注"), new Size(Theme.S(520), Theme.S(276)));
  int pad = Theme.S(28), width = dialog.ClientSize.Width - pad * 2;
  var label = new Label { Text = login.Email + "   ·   " + login.PlanLabel, ForeColor = Theme.Text, Font = Theme.Ui(14, FontStyle.Bold), Left = pad, Top = Theme.S(64), Width = width, Height = Theme.S(28), AutoEllipsis = true, BackColor = Theme.Ink };
  var input = new TextBox { Name = "noteInput", Text = login.Note, MaxLength = 80, BackColor = Theme.Surface, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle, Font = Theme.Ui(14, FontStyle.Regular), Left = pad, Top = Theme.S(104), Width = width };
  var help = new Label { Text = Lang.T("备注只用于本机识别，例如“公司团队”。留空可恢复默认名称。"), ForeColor = Theme.Muted, Font = Theme.Ui(12.5f, FontStyle.Regular), Left = pad, Top = Theme.S(146), Width = width, Height = Theme.S(40), BackColor = Theme.Ink };
  var ok = new DarkButton { Text = Lang.T("保存备注"), Primary = true, Width = Theme.S(132), Height = Theme.S(40) };
  var cancel = new DarkButton { Text = Lang.T("取消"), Width = Theme.S(104), Height = Theme.S(40) };
  ok.Left = dialog.ClientSize.Width - pad - ok.Width; ok.Top = dialog.ClientSize.Height - Theme.S(64);
  cancel.Left = ok.Left - Theme.S(12) - cancel.Width; cancel.Top = ok.Top;
  ok.DialogResult = DialogResult.OK; cancel.DialogResult = DialogResult.Cancel;
  dialog.Controls.AddRange(new Control[] { label, input, help, cancel, ok });
  dialog.AcceptButton = ok; dialog.CancelButton = cancel;
  dialog.Shown += (s, e) => { input.Focus(); input.SelectAll(); };
  return dialog;
 }

 Task EditNote() {
  var login = accounts.SelectedItem as Login; if (login == null) return Task.FromResult(0);
  using (var dialog = CreateNoteDialog(login))
   if (dialog.ShowDialog(this) == DialogResult.OK) {
    string value = ((TextBox)dialog.Controls["noteInput"]).Text.Trim();
    vault.SetNote(login.Key, value); login.Note = value; ApplyFilter(); status.Text = Lang.T("账号备注已保存。");
   }
  return Task.FromResult(0);
 }

 Form CreateLoginDialog() {
  var dialog = NewDialog(Lang.T("添加账号"), new Size(Theme.S(520), Theme.S(300)));
  int pad = Theme.S(28), width = dialog.ClientSize.Width - pad * 2;
  var title = new Label { Text = Lang.T("选择官方登录方式"), Font = Theme.Ui(17, FontStyle.Bold), ForeColor = Theme.Text, Left = pad, Top = Theme.S(64), Width = width, Height = Theme.S(34), BackColor = Theme.Ink };
  var help = new Label { Text = Lang.T("推荐使用浏览器登录。\r\n设备码登录需要账号或组织允许该功能。"), ForeColor = Theme.Muted, Font = Theme.Ui(13, FontStyle.Regular), Left = pad, Top = Theme.S(106), Width = width, Height = Theme.S(54), BackColor = Theme.Ink };
  int half = (width - Theme.S(12)) / 2;
  var browser = new DarkButton { Text = Lang.T("浏览器登录"), Primary = true, Left = pad, Top = Theme.S(184), Width = half, Height = Theme.S(46), DialogResult = DialogResult.Yes };
  var device = new DarkButton { Text = Lang.T("设备码登录"), Left = pad + half + Theme.S(12), Top = Theme.S(184), Width = half, Height = Theme.S(46), DialogResult = DialogResult.No };
  var cancel = new DarkButton { Text = Lang.T("取消"), Width = Theme.S(104), Height = Theme.S(36) };
  cancel.Left = dialog.ClientSize.Width - pad - cancel.Width; cancel.Top = dialog.ClientSize.Height - Theme.S(56); cancel.DialogResult = DialogResult.Cancel;
  dialog.Controls.AddRange(new Control[] { title, help, browser, device, cancel });
  dialog.AcceptButton = browser; dialog.CancelButton = cancel;
  return dialog;
 }

 DialogResult ChooseLoginMethod() { using (var dialog = CreateLoginDialog()) return dialog.ShowDialog(this); }

 Form NewDialog(string title, Size size) {
  var dialog = new DialogFrame { Text = title, Font = Font, BackColor = Theme.Ink, ForeColor = Theme.Text, ClientSize = size };
  dialog.StartPosition = FormStartPosition.CenterParent; dialog.FormBorderStyle = FormBorderStyle.None; dialog.MaximizeBox = false; dialog.MinimizeBox = false; dialog.ShowInTaskbar = false;
  dialog.MinimumSize = size; dialog.MaximumSize = size;
  dialog.HandleCreated += (s, e) => { try { int dark = 1; DwmSetWindowAttribute(dialog.Handle, 20, ref dark, 4); } catch { } };
  return dialog;
 }

 class MenuColors : ProfessionalColorTable {
  public override Color ToolStripDropDownBackground { get { return Theme.Surface; } }
  public override Color ImageMarginGradientBegin { get { return Theme.Surface; } }
  public override Color ImageMarginGradientMiddle { get { return Theme.Surface; } }
  public override Color ImageMarginGradientEnd { get { return Theme.Surface; } }
  public override Color MenuBorder { get { return Theme.Line; } }
  public override Color MenuItemSelected { get { return Theme.SurfaceHi; } }
  public override Color MenuItemSelectedGradientBegin { get { return Theme.SurfaceHi; } }
  public override Color MenuItemSelectedGradientEnd { get { return Theme.SurfaceHi; } }
  public override Color MenuItemBorder { get { return Theme.SurfaceHi; } }
  public override Color SeparatorDark { get { return Theme.LineSoft; } }
  public override Color SeparatorLight { get { return Theme.LineSoft; } }
 }
}

// Borderless modal dialog with a painted caption and a close button.
class DialogFrame : Form {
 CaptionButton closeButton;
 int CaptionHeight { get { return Theme.S(46); } }
 protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ClassStyle |= 0x00020000; return p; } }
 protected override void OnHandleCreated(EventArgs e) {
  base.OnHandleCreated(e);
  if (closeButton == null) {
   closeButton = new CaptionButton { Kind = CaptionButton.Glyph.Close };
   closeButton.Click += (s, ev) => { DialogResult = DialogResult.Cancel; Close(); };
   Controls.Add(closeButton);
   closeButton.BringToFront();
  }
  LayoutCaption();
 }
 protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutCaption(); Invalidate(); }
 void LayoutCaption() { if (closeButton != null) closeButton.SetBounds(ClientSize.Width - Theme.S(46), 0, Theme.S(46), CaptionHeight); }
 protected override void OnPaint(PaintEventArgs e) {
  base.OnPaint(e);
  var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
  int ch = CaptionHeight;
  using (var brush = new SolidBrush(Theme.Surface)) g.FillRectangle(brush, 0, 0, ClientSize.Width, ch);
  using (var pen = new Pen(Theme.LineSoft)) g.DrawLine(pen, 0, ch - 1, ClientSize.Width, ch - 1);
  Theme.TextAt(g, Text, Theme.Ui(13.5f, FontStyle.Regular), new Rectangle(Theme.S(22), 0, ClientSize.Width - Theme.S(80), ch), Theme.Muted, TextFormatFlags.Left);
  Theme.Stroke(g, new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), 0, Theme.Line, 1);
 }
 [DllImport("user32.dll")] static extern bool ReleaseCapture();
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);
 protected override void OnMouseDown(MouseEventArgs e) {
  base.OnMouseDown(e);
  if (e.Button == MouseButtons.Left && e.Y < CaptionHeight && !(closeButton != null && closeButton.Bounds.Contains(e.Location))) {
   ReleaseCapture(); SendMessage(Handle, 0x00A1, (IntPtr)2, IntPtr.Zero);
  }
 }
}
