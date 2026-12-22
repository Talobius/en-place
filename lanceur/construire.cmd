@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
call :build "En place" En-place-Windows Lisez-moi.txt STANDARD || exit /b 1
call :build "En place portable" En-place-Portable Portable.txt PORTABLE || exit /b 1
exit /b 0
:build
set "APP=%~1"
set "ZIP=%~2"
set "GUIDE=%~3"
if not exist "dist\%APP%" mkdir "dist\%APP%"
"%CSC%" /nologo /define:%~4 /target:winexe /optimize+ /codepage:65001 /win32icon:favicon.ico ^
  /out:"dist\%APP%\En place.exe" ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.Security.dll /r:System.Web.Extensions.dll ^
  /resource:index.html,web/index.html /resource:favicon.ico,web/favicon.ico /resource:icone.png,web/icone.png ^
  /resource:polices\lexend-latin.woff2,web/polices/lexend-latin.woff2 ^
  /resource:polices\lexend-latin-ext.woff2,web/polices/lexend-latin-ext.woff2 ^
  /resource:polices\OFL.txt,web/polices/OFL.txt lanceur\EnPlace.cs
if errorlevel 1 exit /b 1
copy /y "%GUIDE%" "dist\%APP%\Lisez-moi.txt" >nul || exit /b 1
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem; $p=Join-Path (Get-Location) 'dist\%ZIP%.zip'; $f=[IO.File]::Create($p); try { $z=New-Object IO.Compression.ZipArchive($f,[IO.Compression.ZipArchiveMode]::Create); try { foreach($n in 'En place.exe','Lisez-moi.txt'){ [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z,(Join-Path (Get-Location) ('dist\%APP%\'+$n)),('%APP%/'+$n)) | Out-Null } } finally { $z.Dispose() } } finally { $f.Dispose() }"
exit /b %errorlevel%
