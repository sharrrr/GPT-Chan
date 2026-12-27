@echo off
setlocal
echo Exit the GPT Chan desktop companion first.
codex.exe plugin remove gpt-chan@sharrrr-pets --json
if errorlevel 1 goto failed
codex.exe plugin marketplace remove sharrrr-pets --json
if errorlevel 1 goto failed
echo Removed the GPT Chan registration. Preferences have been kept.
if /i not "%~1"=="--quiet" pause
exit /b 0
:failed
echo Check the registration with codex plugin list.
if /i not "%~1"=="--quiet" pause
exit /b 1
