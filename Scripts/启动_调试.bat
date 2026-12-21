@echo off
chcp 65001 >nul
setlocal DisableDelayedExpansion

set "NAME=%~n0"
set "SCRIPT=%~dp0%NAME:~-2%\%~n0.ps1"

if not exist "%SCRIPT%" (
    echo [X] "%SCRIPT%"
    pause
    exit /b 1
)

powershell.exe -NoProfile -ExecutionPolicy Bypass -NoExit -File "%SCRIPT%"
endlocal & exit /b %ERRORLEVEL%
