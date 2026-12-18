@echo off
chcp65001 >nul
title NewErp Deploy
net session >nul2>&1
if errorlevel1 (
    echo ==========================================
    echo   Launching as administrator...
    echo   جاري التشغيل كمسؤول...
    echo ==========================================
    powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0NewErp-Deploy.ps1"
