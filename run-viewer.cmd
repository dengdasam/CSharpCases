@echo off
rem ---- Open the C# sample viewer (double-click me) ----
rem Usage:  run-viewer.cmd           open the viewer
rem         run-viewer.cmd 188       open case 188
rem         run-viewer.cmd 188 --run open case 188 and run it
rem
rem NOTE: keep this file ASCII-only. cmd.exe reads .cmd files with the
rem system OEM code page, so UTF-8 Chinese comments turn into garbage.

setlocal
cd /d "%~dp0"

set "EXE=src\CSharpCases.Viewer\bin\Release\net10.0-windows\CSharpCases.Viewer.exe"

if not exist "%EXE%" (
    echo First run: building the viewer, please wait...
    dotnet build src\CSharpCases.Viewer -c Release --nologo -v q
    if errorlevel 1 (
        echo.
        echo Build failed. Make sure the .NET 10 SDK is installed.
        pause
        exit /b 1
    )
)

start "" "%EXE%" %*
exit /b 0
