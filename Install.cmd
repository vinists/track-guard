@echo off
setlocal
set "dir=%LOCALAPPDATA%\TrackGuard"
set "shortcut=Track Guard.lnk"
if not exist "%dir%\TrackGuard.exe" if exist "%LOCALAPPDATA%\TrackGuardM6\TrackGuard.exe" (
    set "dir=%LOCALAPPDATA%\TrackGuardM6"
    set "shortcut=Track Guard M6.lnk"
)
set "exe=%dir%\TrackGuard.exe"
if not exist "%dir%" mkdir "%dir%"
"%windir%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /out:"%exe%" "%~dp0TrackGuard.cs" || goto fail
start "" /wait "%exe%" test
if errorlevel 1 goto fail
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $s=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path ([Environment]::GetFolderPath('Startup')) $env:shortcut)); $s.TargetPath=$env:exe; $s.Save()" || goto fail
start "" "%exe%"
exit /b 0
:fail
echo Setup failed. If Track Guard is running, end TrackGuard.exe in Task Manager and retry.
pause
exit /b 1
