@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist "plugins\gpt-chan\runtime\GPTChan.exe" goto missing
where.exe codex.exe >nul 2>nul || goto nocli
where.exe node.exe >nul 2>nul || goto node
codex.exe plugin marketplace add "%CD%" --json
if errorlevel 1 goto failed
codex.exe plugin add gpt-chan@sharrrr-pets --json
if errorlevel 1 goto failed
echo GPT Chan installed. Review SessionStart in Codex Settings - Hooks before opening a new chat.
echo Keep this directory in place. Run launch.cmd to start the desktop companion manually.
popd
if /i not "%~1"=="--quiet" pause
exit /b 0
:missing
echo Please extract the entire Windows release first.
goto failed
:nocli
echo Install the Codex CLI and add codex.exe to your PATH.
goto failed
:node
echo Install Node.js 24 or later.
:failed
popd
if /i not "%~1"=="--quiet" pause
exit /b 1
