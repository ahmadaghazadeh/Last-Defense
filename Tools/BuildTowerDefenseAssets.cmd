@echo off
setlocal

rem Resolve project root (parent of Tools\) to a canonical absolute path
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

where Unity.exe >nul 2>nul
if %ERRORLEVEL%==0 (
  for /f "delims=" %%U in ('where Unity.exe') do (
    set "UNITY_EXE=%%U"
    goto :found
  )
)

echo Unity.exe was not found. Open the project in Unity and run Tower Defense / Build All Generated Assets.
exit /b 1

:found
echo Building tower defense assets for: %PROJECT_PATH%
echo Using Unity: %UNITY_EXE%
"%UNITY_EXE%" -batchmode -nographics -quit -projectPath "%PROJECT_PATH%" -executeMethod LastDefense.TowerDefense.Editor.TowerDefenseAssetBuilder.BuildAll -logFile "%PROJECT_PATH%\Logs\TowerDefenseAssetBuild.log"
set EXIT_CODE=%ERRORLEVEL%
echo Build finished with exit code %EXIT_CODE%
exit /b %EXIT_CODE%
