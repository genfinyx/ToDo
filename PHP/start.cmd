@echo off
setlocal
cd /d "%~dp0"
set "TODO_PHP=php.exe"
where php.exe >nul 2>nul
if errorlevel 1 (
    set "TODO_PHP="
    for /d %%P in ("%LOCALAPPDATA%\Microsoft\WinGet\Packages\PHP.PHP.8.4_*") do if exist "%%~fP\php.exe" set "TODO_PHP=%%~fP\php.exe"
)
if not defined TODO_PHP (
    echo PHP 8.4 is missing. See README.md.
    pause
    exit /b 1
)
echo Open http://127.0.0.1:8000/ in your browser.
echo TodoServer API: http://127.0.0.1:8080/api/health
echo Press Ctrl+C to stop the website.
"%TODO_PHP%" -S 127.0.0.1:8000 -t public
if errorlevel 1 pause
