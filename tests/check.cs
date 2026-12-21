using System;
using System.Reflection;
class CheckPlan {
 static void Main(){
 var method=typeof(Window).GetMethod("WorkspaceName",BindingFlags.NonPublic|BindingFlags.Static);
 foreach(string line in new[]{"prolite|个人版 / Pro Lite|个人工作区","pro_lite|个人版 / Pro Lite|个人工作区","ProLite|个人版 / Pro Lite|个人工作区","self_serve_business_prolite|团队版 / Business|团队工作区","plus|个人版 / Plus|个人工作区","pro|个人版 / Pro|个人工作区","future|套餐 / future|工作区","unknown|套餐待识别|工作区","enterprise|企业版 / Enterprise|团队工作区"}){
 var a=line.Split('|');var l=new Login{Plan=a[0],Note="",AccountId="12345678"};
 string ws=(string)method.Invoke(null,new object[]{l});
 if(l.PlanLabel!=a[1]||!ws.StartsWith(a[2])||!l.MatchesQuery(a[0]))throw new Exception(line);
 Console.WriteLine(a[0]+" OK");
 }
 }}
