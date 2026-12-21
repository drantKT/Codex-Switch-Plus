using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Window {
 void DrawCard(DrawItemEventArgs e, Login login) {
  var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
  bool selected = (e.State & DrawItemState.Selected) != 0;
  bool live = login.Key == currentKey && !String.IsNullOrEmpty(currentKey);
  bool hover = e.Index == hoveredIndex;

  var card = new Rectangle(e.Bounds.Left + 1, e.Bounds.Top + Theme.S(4), e.Bounds.Width - Theme.S(13), e.Bounds.Height - Theme.S(12));
  int radius = Theme.S(14);
  Color cardFill = selected ? Theme.Selected : hover ? Theme.SurfaceHi : Theme.Surface;
  Theme.Fill(g, card, radius, cardFill);
  Theme.Stroke(g, card, radius, selected ? Theme.Accent : Theme.LineSoft, selected ? 1.5f : 1f);
  if (selected) {
   // accent rail on the left edge of the selected card
   var saved = g.Clip; g.SetClip(Theme.Round(card, radius));
   using (var brush = new SolidBrush(Theme.Accent)) g.FillRectangle(brush, card.Left, card.Top, Theme.S(4), card.Height);
   g.Clip = saved;
  }

  int x = card.Left + Theme.S(22), y = card.Top;
  int split = card.Left + Math.Min(Theme.S(420), (card.Width * 44) / 100);
  int statusTop = card.Bottom - Theme.S(34);

  Theme.TextAt(g, login.Email, Theme.Ui(16, FontStyle.Bold), new Rectangle(x, y + Theme.S(13), split - x - Theme.S(12), Theme.S(26)), Theme.Text, TextFormatFlags.Left);
  Theme.TextAt(g, WorkspaceName(login) + "   ·   " + login.PlanLabel, Theme.Ui(12.5f, FontStyle.Regular), new Rectangle(x, y + Theme.S(42), split - x - Theme.S(12), Theme.S(22)), Theme.Muted, TextFormatFlags.Left);

  // status chip
  Color accent = live ? Theme.Mint : selected ? Theme.AccentHi : Theme.Dim;
  string statusText = live ? Lang.T("正在使用") : selected ? Lang.T("已选择") : Lang.T("可选账号");
  var chipFont = Theme.Ui(12, FontStyle.Regular);
  Size chip = TextRenderer.MeasureText(g, statusText, chipFont, new Size(Theme.S(200), Theme.S(24)), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
  int chipWidth = chip.Width + Theme.S(26), chipHeight = Theme.S(24);
  var chipRect = new Rectangle(x, statusTop, chipWidth, chipHeight);
  Theme.Fill(g, chipRect, chipHeight / 2, Theme.Mix(cardFill, accent, 0.16));
  using (var brush = new SolidBrush(accent)) g.FillEllipse(brush, x + Theme.S(10), statusTop + (chipHeight - Theme.S(8)) / 2, Theme.S(8), Theme.S(8));
  Theme.TextAt(g, statusText, chipFont, new Rectangle(x + Theme.S(24), statusTop, chip.Width, chipHeight), accent, TextFormatFlags.Left);

  using (var pen = new Pen(Theme.LineSoft)) g.DrawLine(pen, split, y + Theme.S(18), split, card.Bottom - Theme.S(18));

  // three-dot menu
  bool menuHover = hoveredMenu && hoveredIndex == e.Index;
  if (menuHover) Theme.Fill(g, new Rectangle(card.Right - Theme.S(42), y + Theme.S(12), Theme.S(30), Theme.S(26)), Theme.S(7), Theme.SurfaceHi);
  Color dotColor = menuHover ? Theme.Text : Theme.Dim;
  int dotX = card.Right - Theme.S(31), dotY = y + Theme.S(25), dot = Theme.S(3);
  using (var brush = new SolidBrush(dotColor)) for (int i = 0; i < 3; i++) g.FillEllipse(brush, dotX + i * Theme.S(7) - dot / 2, dotY - dot / 2, dot, dot);

  // quota columns
  var windows = QuotaDisplay.Parse(login.Quota);
  int n = Math.Min(2, windows.Count), left = split + Theme.S(24);
  int w = (card.Right - left - Theme.S(48)) / Math.Max(1, n);
  int quotaTop = y + Theme.S(18);
  if (n == 0) {
   string message = login.Quota.Contains("过期") ? Lang.T("登录已过期，请重新添加账号") : login.Quota == "读取中…" ? Lang.T("正在读取额度…") : login.Quota.Contains("失败") ? Lang.T("额度读取失败，请刷新重试") : Lang.T("暂无额度数据，请尝试刷新");
   Theme.TextAt(g, message, Theme.Ui(12.5f, FontStyle.Regular), new Rectangle(left, quotaTop + Theme.S(18), Math.Max(Theme.S(80), card.Right - left - Theme.S(48)), Theme.S(30)), login.Quota.Contains("过期") || login.Quota.Contains("失败") ? Theme.Amber : Theme.Muted, TextFormatFlags.Left);
  }
  for (int i = 0; i < n; i++) DrawQuota(g, windows[i], login.Quota, new Rectangle(left + i * w, quotaTop, w - Theme.S(20), Theme.S(64)));
 }

 static string ShortPlan(string label) {
  if (String.IsNullOrEmpty(label)) return null;
  int slash = label.IndexOf(" / ", StringComparison.Ordinal);
  return slash >= 0 ? label.Substring(slash + 3) : label;
 }
}
