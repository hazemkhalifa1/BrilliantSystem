@echo off
setlocal
cd /d "%~dp0"
echo ============================================
echo  BRILLIANT SYSTEM - RUN ALL SERVICES
echo ============================================

echo.
echo [1/1] Stopping existing processes...
powershell -NoProfile -Command "Get-Process | Where-Object { $_.ProcessName -like 'BrilliantSystem*' } | Stop-Process -Force -ErrorAction SilentlyContinue"
powershell -NoProfile -Command "Get-NetTCPConnection -LocalPort 5027 -State Listen -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }"
powershell -NoProfile -Command "Get-NetTCPConnection -LocalPort 5050 -State Listen -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }"
timeout /t 2 /nobreak > nul

echo.
echo ============================================
echo  DONE! Waiting for services...
echo ============================================
echo.
echo Open http://localhost:5050  (Admin@brilliant-eng.com / P@ssw0rd)
echo.
pause