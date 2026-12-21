using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Shared visual tokens for the whole app. Every metric goes through S() so the
// layout keeps its proportions on high-DPI displays (the process is system-DPI aware).
static class Theme {
 public static float Scale=1f;
 public static int S(int value) {return (int)Math.Round(value*Scale,MidpointRounding.AwayFromZero);}
 public static float SF(float value) {return value*Scale;}

 public static readonly Color Ink=Color.FromArgb(12,15,23);
 public static readonly Color Surface=Color.FromArgb(23,28,42);
 public static readonly Color SurfaceHi=Color.FromArgb(31,38,57);
 public static readonly Color Selected=Color.FromArgb(24,38,72);
 public static readonly Color Line=Color.FromArgb(42,50,72);
 public static readonly Color LineSoft=Color.FromArgb(33,40,58);
 public static readonly Color Muted=Color.FromArgb(150,162,186);
 public static readonly Color Dim=Color.FromArgb(108,120,146);
 public static readonly Color Text=Color.FromArgb(238,242,250);
 public static readonly Color Accent=Color.FromArgb(96,144,255);
 public static readonly Color AccentHi=Color.FromArgb(136,176,255);
 public static readonly Color AccentLo=Color.FromArgb(66,108,224);
 public static readonly Color OnAccent=Color.FromArgb(8,14,30);
 public static readonly Color Mint=Color.FromArgb(76,214,162);
 public static readonly Color Amber=Color.FromArgb(242,182,96);
 public static readonly Color Danger=Color.FromArgb(232,96,96);

 public static Font Ui(float px,FontStyle style) {return new Font("Microsoft YaHei UI",SF(px),style,GraphicsUnit.Pixel);}
 public static Font Latin(float px,FontStyle style) {return new Font("Segoe UI",SF(px),style,GraphicsUnit.Pixel);}

 public static GraphicsPath Round(Rectangle r,int radius) {
  var p=new GraphicsPath();
  if(radius<=0||r.Width<=0||r.Height<=0) {p.AddRectangle(r);return p;}
  int d=Math.Min(radius*2,Math.Min(r.Width,r.Height));
  p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();
  return p;
 }

 public static void TextAt(Graphics g,string text,Font f,Rectangle r,Color color,TextFormatFlags flags) {
  TextRenderer.DrawText(g,text,f,r,color,flags|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding);
 }

 public static void Fill(Graphics g,Rectangle r,int radius,Color color) {using(var path=Round(r,radius))using(var brush=new SolidBrush(color))g.FillPath(brush,path);}
 public static void Stroke(Graphics g,Rectangle r,int radius,Color color,float width) {using(var path=Round(r,radius))using(var pen=new Pen(color,width))g.DrawPath(pen,path);}

 // Progress track with a rounded value segment clipped to the track.
 public static void Bar(Graphics g,Rectangle r,double ratio,Color track,Color fill) {
  int radius=r.Height/2;
  using(var path=Round(r,radius))using(var brush=new SolidBrush(track))g.FillPath(brush,path);
  int width=(int)Math.Round(r.Width*Math.Max(0,Math.Min(1,ratio)));
  if(width<=0)return;
  var saved=g.Clip;
  g.SetClip(r);
  using(var path=Round(new Rectangle(r.X,r.Y,Math.Max(width,r.Height),r.Height),radius))using(var brush=new SolidBrush(fill))g.FillPath(brush,path);
  g.Clip=saved;
 }

 public static Color Mix(Color a,Color b,double t) {
  t=Math.Max(0,Math.Min(1,t));
  return Color.FromArgb((int)Math.Round(a.R+(b.R-a.R)*t),(int)Math.Round(a.G+(b.G-a.G)*t),(int)Math.Round(a.B+(b.B-a.B)*t));
 }
}
