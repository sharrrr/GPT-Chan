@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist "plugins\gpt-chan\runtime\GPTChan.exe" goto missing
set "cli="
for %%G in (codex.exe) do set "cli=%%~$PATH:G"
if not defined cli if exist "%LOCALAPPDATA%\Programs\OpenAI\Codex\bin\codex.exe" set "cli=%LOCALAPPDATA%\Programs\OpenAI\Codex\bin\codex.exe"
if not defined cli if exist "%LOCALAPPDATA%\OpenAI\Codex\bin" (
  for /f "delims=" %%G in ('dir /b /a:d /o:-d "%LOCALAPPDATA%\OpenAI\Codex\bin"') do if not defined cli if exist "%LOCALAPPDATA%\OpenAI\Codex\bin\%%G\codex.exe" set "cli=%LOCALAPPDATA%\OpenAI\Codex\bin\%%G\codex.exe"
)
if not defined cli for %%G in (codex.cmd) do set "cli=%%~$PATH:G"
if not defined cli goto nocli
where.exe node.exe >nul 2>nul || goto node
call "%cli%" plugin marketplace add "%CD%" --json
if errorlevel 1 goto failed
call "%cli%" plugin add gpt-chan@sharrrr-pets --json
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
echo Install the Codex CLI or add its bin directory to PATH.
goto failed
:node
echo Install Node.js 24 or later.
:failed
popd
if /i not "%~1"=="--quiet" pause
exit /b 1
