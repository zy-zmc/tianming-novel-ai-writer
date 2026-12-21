@echo off
chcp 65001 >nul
setlocal DisableDelayedExpansion
pushd "%~dp0..\Core\App" || exit /b 1

dotnet build -c Debug --nologo
set "CODE=%ERRORLEVEL%"
popd

pause
endlocal & exit /b %CODE%
