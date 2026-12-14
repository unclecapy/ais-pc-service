@echo off
cd /d "%~dp0"
dotnet build Forms -m:1
if errorlevel 1 (
    pause
    exit /b 1
)
dotnet Forms/bin/Debug/net10.0-windows/Forms.dll
if errorlevel 1 pause
