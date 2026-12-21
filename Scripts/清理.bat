@echo off
chcp 65001 >nul
setlocal DisableDelayedExpansion
pushd "%~dp0.." || exit /b 1

if not exist "Core\App\*.csproj" goto failed
if not exist "Core\App\App.xaml" goto failed

powershell.exe -NoProfile -NonInteractive -Command ^
    "$ErrorActionPreference = 'Stop';" ^
    "function CheckDirectory($dir, $recurse) {" ^
    "    if ($dir.Name -eq 'Storage' -or ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint)) { Write-Host ('[!] ' + $dir.FullName); exit 1 };" ^
    "    if ($recurse) { foreach ($child in $dir.EnumerateDirectories()) { CheckDirectory $child $true } }" ^
    "};" ^
    "CheckDirectory (Get-Item -LiteralPath 'Core' -Force) $false;" ^
    "CheckDirectory (Get-Item -LiteralPath 'Core\App' -Force) $false;" ^
    "foreach ($path in 'Core\App\bin','Core\App\obj') { if (Test-Path -LiteralPath $path) { CheckDirectory (Get-Item -LiteralPath $path -Force) $true } }"
if not "%errorlevel%"=="0" goto failed

if exist "Core\App\bin\" (
    echo [%~n0] Core\App\bin
    rd /s /q "Core\App\bin"
    if exist "Core\App\bin\" goto failed
)

if exist "Core\App\obj\" (
    echo [%~n0] Core\App\obj
    rd /s /q "Core\App\obj"
    if exist "Core\App\obj\" goto failed
)

popd
echo [OK] %~n0
pause
endlocal & exit /b 0

:failed
popd
echo [X] %~n0
pause
endlocal & exit /b 1
