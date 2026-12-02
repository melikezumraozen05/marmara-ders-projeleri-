@echo off
setlocal
cd /d "%~dp0"
where py >nul 2>&1
if not errorlevel 1 (
    py -3 siteyi_baslat.py
    if not errorlevel 1 exit /b
)
where python >nul 2>&1
if not errorlevel 1 (
    python siteyi_baslat.py
    if not errorlevel 1 exit /b
)
echo CyberGear baslatilamadi. Python 3 kurulumunu kontrol edin.
pause
