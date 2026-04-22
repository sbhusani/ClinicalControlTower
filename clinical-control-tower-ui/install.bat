@echo off
echo Installing Angular dependencies...
cd /d "%~dp0"
call npm install
if %errorlevel% neq 0 (
    echo Failed to install dependencies
    pause
    exit /b %errorlevel%
)
echo Dependencies installed successfully!
echo.
echo To start the development server, run:
echo npm start
echo.
pause