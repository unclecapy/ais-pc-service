@echo off
cd /d "%~dp0"
dotnet build Checks -m:1
if errorlevel 1 (
    pause
    exit /b 1
)
dotnet Checks/bin/Debug/net10.0-windows/Checks.dll
pause
