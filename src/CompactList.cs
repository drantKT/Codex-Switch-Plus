using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

class CompactList : ListBox {
 public event EventHandler ViewportChanged;
 [DllImport("user32.dll")] static extern bool ShowScrollBar(IntPtr hwnd, int bar, bool show);
 bool hiding;
 protected override CreateParams CreateParams { get { var p = base.CreateParams; p.Style &= ~0x00200000; return p; } }
 protected override void WndProc(ref Message m) {
  base.WndProc(ref m);
  if (!hiding && IsHandleCreated && (m.Msg == 0xF || m.Msg == 5 || m.Msg == 0x115 || m.Msg == 0x20A || m.Msg == 0x100 || m.Msg == 0x197 || m.Msg == 0x180 || m.Msg == 0x184)) {
   hiding = true; try { ShowScrollBar(Handle, 1, false); } finally { hiding = false; }
   if (ViewportChanged != null) ViewportChanged(this, EventArgs.Empty);
  }
 }
}

class ScrollRail : Control {
 readonly AccountGrid list; bool dragging; int grab; bool hover;
 public ScrollRail(AccountGrid target) {
  list = target;
  SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
  BackColor = Theme.Ink; Width = Theme.S(14); Cursor = Cursors.Hand; AccessibleName = Lang.T("账号列表滚动条");
  list.ViewportChanged += (s, e) => Invalidate(); list.Resize += (s, e) => Invalidate();
 }
 int Rows { get { return list.VisibleRows; } }
 int Maximum { get { return list.MaximumTop; } }
 Rectangle Thumb {
  get {
   int height = Math.Min(Height, Math.Max(Theme.S(32), Height * Rows / Math.Max(1, list.TotalRows)));
   int top = Maximum == 0 ? 0 : (int)((Height - height) * (double)list.TopRow / Maximum);
   return new Rectangle(Theme.S(4), top, Theme.S(5), height);
  }
 }
 protected override void OnPaint(PaintEventArgs e) {
  base.OnPaint(e); if (Maximum == 0) return;
  var r = Thumb;
  Theme.Fill(e.Graphics, r, r.Width / 2, dragging || hover ? Theme.Dim : Theme.Line);
 }
 protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
 protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
 void SetTop(int y) {
  var thumb = Thumb; int range = Height - thumb.Height;
  list.TopRow = range <= 0 ? 0 : Math.Max(0, Math.Min(Maximum, (int)Math.Round((y - grab) * (double)Maximum / range)));
  Invalidate();
 }
 protected override void OnMouseDown(MouseEventArgs e) {
  base.OnMouseDown(e); if (Maximum == 0) return;
  var thumb = Thumb; grab = thumb.Contains(e.Location) ? e.Y - thumb.Top : thumb.Height / 2; dragging = true; Capture = true; SetTop(e.Y);
 }
 protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (dragging) SetTop(e.Y); }
 protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); dragging = false; Capture = false; Invalidate(); }
 protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) { dragging = false; Invalidate(); } }
 protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); list.TopRow = Math.Max(0, Math.Min(Maximum, list.TopRow - Math.Sign(e.Delta) * 3)); Invalidate(); }
}
