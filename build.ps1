$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force build,dist | Out-Null
$common = @("/nologo","/platform:x64","/optimize+","/codepage:65001","/r:System.Security.dll","/r:System.Web.Extensions.dll","/r:System.Management.dll","/r:System.Drawing.dll","/r:System.Windows.Forms.dll","/r:Accessibility.dll")
& $csc @common /target:winexe /win32icon:Orbit.ico /win32manifest:src\App.manifest /out:dist\CodexSwitchPlus.exe src\*.cs
if ($LASTEXITCODE) { throw "Build failed" }
foreach ($test in "Tests","CheckPlan","LanguageTests") {
    & $csc @common "/main:$test" "/out:build\$test.exe" src\*.cs tests\*.cs
    if ($LASTEXITCODE) {throw "Test build failed"}
    & ".\build\$test.exe"
    if ($LASTEXITCODE) {throw "Test failed"}
}
Copy-Item LICENSE dist
