@echo off
cd /d "%~dp0"
dotnet build View -m:1
if errorlevel 1 (
    pause
    exit /b 1
)
dotnet View/bin/Debug/net10.0-windows/View.dll
if errorlevel 1 pause
