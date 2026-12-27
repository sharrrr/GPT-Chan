@echo off
setlocal
set "cli="
for %%G in (codex.exe) do set "cli=%%~$PATH:G"
if not defined cli if exist "%LOCALAPPDATA%\Programs\OpenAI\Codex\bin\codex.exe" set "cli=%LOCALAPPDATA%\Programs\OpenAI\Codex\bin\codex.exe"
if not defined cli if exist "%LOCALAPPDATA%\OpenAI\Codex\bin" (
  for /f "delims=" %%G in ('dir /b /a:d /o:-d "%LOCALAPPDATA%\OpenAI\Codex\bin"') do if not defined cli if exist "%LOCALAPPDATA%\OpenAI\Codex\bin\%%G\codex.exe" set "cli=%LOCALAPPDATA%\OpenAI\Codex\bin\%%G\codex.exe"
)
if not defined cli for %%G in (codex.cmd) do set "cli=%%~$PATH:G"
if not defined cli goto failed
echo Exit the GPT Chan desktop companion first.
call "%cli%" plugin remove gpt-chan@sharrrr-pets --json
if errorlevel 1 goto failed
call "%cli%" plugin marketplace remove sharrrr-pets --json
if errorlevel 1 goto failed
echo Removed the GPT Chan registration. Preferences have been kept.
if /i not "%~1"=="--quiet" pause
exit /b 0
:failed
echo Check the registration with codex plugin list.
if /i not "%~1"=="--quiet" pause
exit /b 1
