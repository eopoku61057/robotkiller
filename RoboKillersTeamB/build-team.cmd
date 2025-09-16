@echo off
echo Building RoboKillers Team - 5-Bot Lethal Formation...

echo.
echo [1/5] Building RoboKillersTeamBCommanderBot...
cd RoboKillersTeamBCommanderBot
dotnet build -c Release
if %ERRORLEVEL% NEQ 0 (
    echo FAILED: RoboKillersTeamBCommanderBot build failed
    cd ..
    pause
    exit /b 1
)
cd ..

echo.
echo [2/5] Building RoboKillersTeamBDefenderBot...
cd RoboKillersTeamBDefenderBot
dotnet build -c Release
if %ERRORLEVEL% NEQ 0 (
    echo FAILED: RoboKillersTeamBDefenderBot build failed
    cd ..
    pause
    exit /b 1
)
cd ..

echo.
echo [3/5] Building RoboKillersTeamBAssaultBot...
cd RoboKillersTeamBAssaultBot
dotnet build -c Release
if %ERRORLEVEL% NEQ 0 (
    echo FAILED: RoboKillersTeamBAssaultBot build failed
    cd ..
    pause
    exit /b 1
)
cd ..

echo.
echo [4/5] Building RoboKillersTeamBSniperBot...
cd RoboKillersTeamBSniperBot
dotnet build -c Release
if %ERRORLEVEL% NEQ 0 (
    echo FAILED: RoboKillersTeamBSniperBot build failed
    cd ..
    pause
    exit /b 1
)
cd ..

echo.
echo [5/5] Building RoboKillersTeamBSupportBot...
cd RoboKillersTeamBSupportBot
dotnet build -c Release
if %ERRORLEVEL% NEQ 0 (
    echo FAILED: RoboKillersTeamBSupportBot build failed
    cd ..
    pause
    exit /b 1
)
cd ..

echo.
echo ========================================
echo   ROBOKILLERS TEAM BUILD COMPLETE!
echo ========================================
echo.
echo All 5 lethal bots compiled successfully:
echo   - RoboKillersTeamBCommanderBot (Team Leader)
echo   - RoboKillersTeamBDefenderBot (Corner Defense)
echo   - RoboKillersTeamBAssaultBot (Aggressive Hunter)
echo   - RoboKillersTeamBSniperBot (Precision Shooter)
echo   - RoboKillersTeamBSupportBot (Mobile Support)
echo.
echo Ready for battle! Load RoboKillers.json in Robocode Tank Royale.
echo The enemy teams don't stand a chance!
echo.
pause
