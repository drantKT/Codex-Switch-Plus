using System;
using System.Reflection;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
class UiGridCheck {
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
 struct NativeRect {public int Left,Top,Right,Bottom;}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out NativeRect rect);
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Check(bool value,string name){if(!value)throw new Exception(name);}
 static object Field(Type type,object instance,string name){return type.GetField(name,flags).GetValue(instance);}
 static void Shot(Control control,string path){using(var image=new Bitmap(control.Width,control.Height)){control.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));using(var client=image.Clone(new Rectangle(Point.Empty,control.ClientSize),image.PixelFormat))client.Save(path);}}
 static int Prop(object instance,string name){return (int)instance.GetType().GetProperty(name).GetValue(instance,null);}
 [STAThread]static int Main(string[] args){
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  var asm=Assembly.LoadFrom(Path.GetFullPath(args[0]));var type=asm.GetType("Window");var form=(Form)Activator.CreateInstance(type,new object[]{true});int result=1;
  form.Shown+=(s,e)=>{var timer=new Timer{Interval=700};timer.Tick+=(sender,ev)=>{timer.Stop();try{
   var list=(ListBox)Field(type,form,"accounts");var grid=(Control)Field(type,form,"grid");var mode=(Button)Field(type,form,"mode");
   Func<bool> canSwitch=()=> (bool)type.GetMethod("CanSwitch",flags).Invoke(form,new object[]{list.SelectedItem});
   Check(form.FormBorderStyle==FormBorderStyle.None,"native frame");
   Check(grid.Height==Prop(grid,"RowHeight"),"single row should fit exactly");
   var search=(TextBox)Field(type,form,"search");
   var toolbar=search.Parent.Parent;
   var firstCard=(Rectangle)grid.GetType().GetMethod("SurfaceBounds").Invoke(grid,new object[]{0});
   Check(toolbar.Top==8&&grid.Left+firstCard.Left==4,"consistent window inset");
   Check(search.Left==36&&search.Top>0,"initial search clips frame");
   search.Focus();
   Application.DoEvents();
   Check(search.Focused&&search.Left>0,"focused search clips frame");
   Shot(form,Path.Combine(Path.GetDirectoryName(args[1]),"cards.png"));
   mode.PerformClick();
   Check(Prop(grid,"Columns")==1&&grid.Height==3*Prop(grid,"RowHeight"),"list height");
   Shot(form,Path.Combine(Path.GetDirectoryName(args[1]),"list.png"));
   mode.PerformClick();
   Check(form.Controls.Find("moreButton",true).Length==0,"redundant more menu remains");Check(Prop(grid,"Columns")==3,"default should have three columns");
   Check(grid.AccessibilityObject.GetChildCount()==3&&grid.AccessibilityObject.GetChild(1).Name.Contains("lin@example.com"),"account cards must expose accessible identities");
   list.SelectedIndex=0;grid.GetType().GetMethod("OnKeyDown",flags).Invoke(grid,new object[]{new KeyEventArgs(Keys.Right)});Check(list.SelectedIndex==1,"right arrow must select next card");
   grid.GetType().GetMethod("OnKeyDown",flags).Invoke(grid,new object[]{new KeyEventArgs(Keys.Down)});Check(list.SelectedIndex==2&&canSwitch(),"down arrow and dock");
   list.SelectedIndex=0;Check(!canSwitch(),"active-account protection");list.SelectedIndex=2;
   list.SelectedIndex=1;Check(canSwitch()&&grid.AccessibilityObject.GetChild(1).Name.Contains("个人工作区"),"same email workspace");Shot(form,Path.Combine(Path.GetDirectoryName(args[1]),"preview.png"));list.SelectedIndex=2;
   var editBounds=(Rectangle)type.GetMethod("NoteEditBounds",flags).Invoke(form,new object[]{2});
   var editClick=new MouseEventArgs(MouseButtons.Left,1,editBounds.Right-9,editBounds.Y+12,0);
   grid.GetType().GetMethod("OnMouseDown",flags).Invoke(grid,new object[]{editClick});
   grid.GetType().GetMethod("OnMouseUp",flags).Invoke(grid,new object[]{editClick});
   var editor=(TextBox)Field(type,form,"noteEditor");
   Check(editor.Visible&&editor.Focused&&form.OwnedForms.Length==0,"inline name editor must receive focus without a dialog");
   editor.Text="界面测试备注";
   Shot(form,Path.Combine(Path.GetDirectoryName(args[1]),"inline-edit.png"));
   typeof(Control).GetMethod("OnKeyDown",flags).Invoke(editor,new object[]{new KeyEventArgs(Keys.Enter)});
   Check(!editor.Visible&&grid.AccessibilityObject.GetChild(2).Name.Contains("界面测试备注"),"Enter saves the name edit");
   grid.GetType().GetMethod("OnKeyDown",flags).Invoke(grid,new object[]{new KeyEventArgs(Keys.F2)});
   editor.Text="取消测试";
   typeof(Control).GetMethod("OnKeyDown",flags).Invoke(editor,new object[]{new KeyEventArgs(Keys.Escape)});
   Check(!editor.Visible&&grid.AccessibilityObject.GetChild(2).Name.Contains("界面测试备注"),"Esc cancels the name edit");
   list.Items[2].GetType().GetField("Note").SetValue(list.Items[2],"设计团队");
   var layout=(TableLayoutPanel)Field(type,form,"layout");layout.RowStyles[4].Height=42;foreach(string name in new[]{"confirm","restore"})((Button)Field(type,form,name)).Visible=true;
   form.ClientSize=new Size(960,700);form.PerformLayout();Application.DoEvents();Check(!canSwitch(),"pending confirmation protection");Check(Prop(grid,"Columns")==2,"two columns with recovery");Check(grid.Height>=Prop(grid,"RowHeight")*2,"three accounts should fit with recovery controls");
   foreach(string name in new[]{"confirm","restore"}){var b=(Button)Field(type,form,name);Check(b.Visible&&b.Bottom<=b.Parent.ClientSize.Height&&form.PointToClient(b.PointToScreen(new Point(0,b.Height))).Y<=form.ClientSize.Height,"recovery clipped");}
   Check(search.Left==36&&search.Width>30,"search overlaps label after resize");
   object login=list.Items[2];login.GetType().GetField("Quota").SetValue(login,"读取失败 · 登录凭据已过期");grid.Invalidate();Shot(form,args[1]);
   layout.RowStyles[4].Height=0;foreach(string name in new[]{"confirm","restore"})((Button)Field(type,form,name)).Visible=false;
   foreach(string method in new[]{"CreateLoginDialog"})using(var dialog=(Form)type.GetMethod(method,flags).Invoke(form,null)){Check(dialog.AcceptButton!=null&&dialog.CancelButton!=null,"dialog keyboard actions");dialog.Show(form);Application.DoEvents();Shot(dialog,Path.Combine(Path.GetDirectoryName(args[1]),method+".png"));dialog.Close();}
   var all=(System.Collections.IList)Field(type,form,"allAccounts");for(int i=0;i<40;i++){object item=Activator.CreateInstance(login.GetType());item.GetType().GetField("Email").SetValue(item,"account"+i+"@example.test");item.GetType().GetField("Key").SetValue(item,"test-"+i);item.GetType().GetField("AccountId").SetValue(item,"workspace-"+i);all.Add(item);}
   type.GetMethod("ApplyFilter",flags).Invoke(form,null);list.SelectedIndex=list.Items.Count-1;Check(Prop(grid,"TopRow")>0,"selection should scroll card into view");
   search.Text="account39@";Check(Prop(grid,"Columns")==1&&list.Items.Count==1&&list.SelectedItem.ToString().Contains("account39@"),"search selection");search.Text="not-found";Check(list.Items.Count==0&&!canSwitch(),"empty-result protection");search.Clear();Check(list.Items.Count==43,"clearing search preserves accounts");
   Control rail=null;foreach(Control c in grid.Parent.Controls)if(c.GetType().Name=="ScrollRail")rail=c;Check(rail!=null,"missing rail");
   rail.GetType().GetMethod("OnMouseDown",flags).Invoke(rail,new object[]{new MouseEventArgs(MouseButtons.Left,1,6,rail.Height-2,0)});int bottom=Prop(grid,"TopRow");Check(bottom>10,"rail click");
   rail.GetType().GetMethod("OnMouseMove",flags).Invoke(rail,new object[]{new MouseEventArgs(MouseButtons.Left,0,6,rail.Height/2,0)});Check(Prop(grid,"TopRow")<bottom,"rail drag");rail.GetType().GetMethod("OnMouseUp",flags).Invoke(rail,new object[]{new MouseEventArgs(MouseButtons.Left,1,6,rail.Height/2,0)});int before=Prop(grid,"TopRow");rail.GetType().GetMethod("OnMouseWheel",flags).Invoke(rail,new object[]{new MouseEventArgs(MouseButtons.None,0,6,20,120)});Check(Prop(grid,"TopRow")<before,"rail wheel");
   Shot(form,Path.Combine(Path.GetDirectoryName(args[1]),"many-grid-accounts.png"));form.ClientSize=new Size(840,700);form.PerformLayout();Application.DoEvents();Check(Prop(grid,"Columns")==2,"narrow cards should fit two columns");
   layout.GetType().GetMethod("OnMouseMove",flags).Invoke(layout,new object[]{new MouseEventArgs(MouseButtons.None,0,200,1,0)});
   Check(layout.Cursor==Cursors.SizeNS,"top border resize cursor");
   grid.GetType().GetMethod("OnMouseEnter",flags).Invoke(grid,new object[]{EventArgs.Empty});
   var gap=grid.GetType().GetMethod("CardBounds").Invoke(grid,new object[]{0});
   var cell=(Rectangle)gap;
   grid.GetType().GetMethod("OnMouseMove",flags).Invoke(grid,new object[]{new MouseEventArgs(MouseButtons.None,0,cell.Right-1,40,0)});
   Check(layout.Cursor==Cursors.Default&&grid.Cursor==Cursors.Default,"interior gap should have normal cursor");
   var resizeEdge=type.GetMethod("ResizeEdge",flags);
   NativeRect actual;GetClientRect(form.Handle,out actual);
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(5,100)})==0,"inside left edge");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(actual.Right-5,100)})==0,"inside right edge");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(100,8)})==0,"inside top edge");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(100,actual.Bottom-9)})==0,"inside bottom edge");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(1,1)})==13,"top-left resize");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(actual.Right-1,1)})==14,"top-right resize");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(1,actual.Bottom-1)})==16,"bottom-left resize");
   Check((int)resizeEdge.Invoke(form,new object[]{new Point(actual.Right-1,actual.Bottom-1)})==17,"bottom-right resize");
   typeof(Form).GetMethod("OnResizeBegin",flags).Invoke(form,new object[]{EventArgs.Empty});
   form.ClientSize=new Size(880,Prop(grid,"RowHeight")+160);
   typeof(Form).GetMethod("OnResizeEnd",flags).Invoke(form,new object[]{EventArgs.Empty});
   search.Text="account39@";
   Check(form.ClientSize==new Size(880,Prop(grid,"RowHeight")+160),"manual size must survive filtering");
   result=0;Console.WriteLine("PASS: three-column cards, responsive two/one columns, keyboard navigation, 43-account search, rail, dialogs and no More menu");
  }catch(Exception ex){Console.WriteLine("FAIL: "+ex.Message);}finally{timer.Dispose();form.Close();}};timer.Start();};Application.Run(form);return result;
 }
}
