@echo off
setlocal
cd /d "%~dp0"
if not exist "plugins\gpt-chan\runtime\GPTChan.exe" (
  echo Extract the entire release archive before running.
  pause
  exit /b 1
)
start "" "plugins\gpt-chan\runtime\GPTChan.exe"
