@echo off
cd /d "%~dp0"
set "DEST=%LOCALAPPDATA%\HostBot"
if not exist "%DEST%" mkdir "%DEST%"

"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /r:System.Windows.Forms.dll /r:System.Drawing.dll /win32icon:logo.ico /out:"%DEST%\HostBot.exe" HostBot.cs

if errorlevel 1 (
    echo Falha ao criar o HostBot.exe
    pause
    exit /b 1
)

powershell -NoProfile -Command "$s=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path ([Environment]::GetFolderPath('Desktop')) 'HostBot.lnk'));$s.TargetPath=Join-Path $env:LOCALAPPDATA 'HostBot\HostBot.exe';$s.Save()"

echo HostBot instalado. Abra pelo atalho na area de trabalho.
pause
