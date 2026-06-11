@echo off
setlocal

cd /d "%~dp0.."
set "PROJECT_PATH=%CD%"

if not exist "%PROJECT_PATH%\Logs" mkdir "%PROJECT_PATH%\Logs"

set "UNITY_EXE="
for %%I in (
  "C:\Program Files\Unity\Hub\Editor\6000.4.9f1\Editor\Unity.exe"
  "C:\Program Files\Unity\Hub\Editor\6000.0.0f1\Editor\Unity.exe"
) do (
  if exist %%~I (
    set "UNITY_EXE=%%~I"
    goto :found
  )
)

echo Unity.exe was not found.
exit /b 1

:found
echo Running full tower defense setup for: %PROJECT_PATH%
"%UNITY_EXE%" -batchmode -nographics -quit -projectPath "%PROJECT_PATH%" -executeMethod LastDefense.TowerDefense.Editor.TowerDefenseSetupRunner.RunFullSetup -logFile "%PROJECT_PATH%\Logs\TowerDefenseFullSetup.log"
set EXIT_CODE=%ERRORLEVEL%
echo Setup finished with exit code %EXIT_CODE%
exit /b %EXIT_CODE%
