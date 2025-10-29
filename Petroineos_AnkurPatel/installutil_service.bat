@echo off
REM Install/Uninstall using InstallUtil (handles ProjectInstaller)
set FX32=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\InstallUtil.exe
set FX64=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe

set INSTALLUTIL=%FX32%

echo Uninstalling previous (ignore errors)...
"%INSTALLUTIL%" /u "$(TargetPath)" >nul 2>&1

echo Installing...
"%INSTALLUTIL%" "$(TargetPath)"

echo Starting service...
net start "Intraday Reporting Service"