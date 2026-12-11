@echo off
echo ============================================
echo  BUILDING EHIVE INVENTORY SYSTEM
echo  With Professional UI Enhancements
echo ============================================
echo.
echo [Step 1/2] Building project...
dotnet build --configuration Debug
echo.
echo [Step 2/2] Build complete!
echo.
echo ============================================
echo  To run the application:
echo  1. Press F5 in your IDE
echo  2. Or run: .\bin\Debug\net10.0-windows\ProductInventorySystem.exe
echo ============================================
pause
