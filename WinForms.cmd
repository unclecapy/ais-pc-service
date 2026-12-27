@echo off
cd /d "%~dp0"
dotnet build Presenter -m:1
if errorlevel 1 (
    pause
    exit /b 1
)
dotnet Presenter/bin/Debug/net10.0-windows/Presenter.dll
if errorlevel 1 pause
