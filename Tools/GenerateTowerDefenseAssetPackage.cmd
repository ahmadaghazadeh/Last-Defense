@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0GenerateTowerDefenseAssetPackage.ps1" %*
