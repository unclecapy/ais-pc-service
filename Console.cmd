@echo off
cd /d "%~dp0"
dotnet build Terminal -m:1
if errorlevel 1 (
    pause
    exit /b 1
)
dotnet Terminal/bin/Debug/net10.0-windows/Terminal.dll
if errorlevel 1 pause
