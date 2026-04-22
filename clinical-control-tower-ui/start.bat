@echo off
echo Starting Clinical Control Tower UI...
cd /d "%~dp0"
echo N | call npm start
pause