@echo off
setlocal
cd /d "%~dp0\.."

dotnet restore GitIgnoreZipper.slnx || exit /b 1
dotnet publish src\GitIgnoreZipper\GitIgnoreZipper.csproj ^
  -c Release ^
  -r win-arm64 ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:DebugType=None ^
  -p:DebugSymbols=false ^
  -o publish\win-arm64 || exit /b 1

echo.
echo Created publish\win-arm64\GitIgnoreZipper.exe
endlocal
