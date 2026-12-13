$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$out = Join-Path (Get-Location) 'dist'
New-Item -ItemType Directory -Force $out | Out-Null
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)) { throw '64-bit .NET Framework C# compiler not found.' }
& $csc /nologo /target:winexe /platform:x64 /optimize+ /out:"$out\EglupeNet-TV-Setup.exe" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.dll /resource:menu/index.html,index.html /resource:menu/style.css,style.css /resource:menu/menu.js,menu.js windows/Program.cs
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
Get-FileHash "$out\EglupeNet-TV-Setup.exe" -Algorithm SHA256 | Format-List
