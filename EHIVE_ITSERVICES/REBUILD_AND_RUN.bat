@echo off
echo ============================================
echo  EHIVE INVENTORY SYSTEM - REBUILD SCRIPT
echo ============================================
echo.

echo [1/4] Closing any running instances...
taskkill /F /IM ProductInventorySystem.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo [2/4] Cleaning old build files...
rmdir /s /q bin 2>nul
rmdir /s /q obj\Debug 2>nul

echo [3/4] Building with new UI...
dotnet build --configuration Debug --no-restore

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ❌ Build FAILED! Check errors above.
    pause
    exit /b 1
)

echo.
echo ✓ Build SUCCESS!
echo.
echo [4/4] Starting application...
start "" "bin\Debug\net10.0-windows\ProductInventorySystem.exe"

echo.
echo ============================================
echo  APPLICATION LAUNCHED!
echo  Check for the login window
echo ============================================
timeout /t 3
