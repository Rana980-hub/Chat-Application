@echo off
echo Starting ChatApp Server and Client...
echo.
echo Server: http://localhost:5247
echo Client: http://localhost:5231
echo.
echo Press Ctrl+C in each window to stop.
echo.

start "ChatApp SERVER" cmd /k "cd /d "%~dp0ChatApp.Server" && dotnet run --launch-profile http"
timeout /t 3 /nobreak >nul
start "ChatApp CLIENT" cmd /k "cd /d "%~dp0ChatApp.Client" && dotnet run --launch-profile http"

echo Both started! Open http://localhost:5231 in browser.
