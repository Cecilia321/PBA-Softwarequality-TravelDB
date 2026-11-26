@echo off
cd /d "c:\Users\wawer\source\repos\PBA-Softwarequality-TravelDB"
git diff -- "TravelApp.API/Development/PostmanStartupExtensions.cs" "TravelApp.API/Development/Sync-PostmanCollection.ps1" "TravelApp.API/appsettings.json" "TravelApp.API/Program.cs" > "_gitdiff_tmp.txt" 2>&1
echo.>> "_gitdiff_tmp.txt"
echo ===== CACHED =====>> "_gitdiff_tmp.txt"
git diff --cached -- "TravelApp.API/Development/PostmanStartupExtensions.cs" "TravelApp.API/Development/Sync-PostmanCollection.ps1" "TravelApp.API/appsettings.json" "TravelApp.API/Program.cs" >> "_gitdiff_tmp.txt" 2>&1
echo.>> "_gitdiff_tmp.txt"
echo ===== STATUS =====>> "_gitdiff_tmp.txt"
git status --short -- "TravelApp.API/Development/PostmanStartupExtensions.cs" "TravelApp.API/Development/Sync-PostmanCollection.ps1" "TravelApp.API/appsettings.json" "TravelApp.API/Program.cs" >> "_gitdiff_tmp.txt" 2>&1
echo ===== END =====>> "_gitdiff_tmp.txt"
c:\Users\wawer\source\repos\PBA-Softwarequality-TravelDB\_gitdiff_run.cmd
