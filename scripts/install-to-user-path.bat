@echo off
setlocal
set "SOURCE=%~dp0\..\publish\win-x64\GitIgnoreZipper.exe"
set "TARGET=%LOCALAPPDATA%\GitIgnoreZipper"

if not exist "%SOURCE%" (
  echo Executable not found: %SOURCE%
  echo Run scripts\build-win-x64.bat first.
  exit /b 1
)

if not exist "%TARGET%" mkdir "%TARGET%"
copy /Y "%SOURCE%" "%TARGET%\GitIgnoreZipper.exe" >nul || exit /b 1

powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$target = '%TARGET%'; $userPath = [Environment]::GetEnvironmentVariable('Path', 'User'); if (($userPath -split ';') -notcontains $target) { [Environment]::SetEnvironmentVariable('Path', (($userPath.TrimEnd(';') + ';' + $target).Trim(';')), 'User') }" || exit /b 1

echo Installed to %TARGET%
echo Open a new terminal before running GitIgnoreZipper.
endlocal
