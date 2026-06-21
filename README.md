# GitIgnoreZipper

A .NET 10 command-line utility that creates a ZIP containing only files Git considers includable.

It delegates ignore-rule evaluation to Git:

```text
git ls-files --cached --others --exclude-standard -z
```

That means it respects:

- root and nested `.gitignore` files;
- negated rules such as `!important.log`;
- `.git/info/exclude`;
- global Git exclusions;
- tracked files and untracked non-ignored files;
- file names containing spaces or Unicode characters.

## Solution structure

```text
GitIgnoreZipper.slnx
src/
  GitIgnoreZipper/
    GitIgnoreZipper.csproj
scripts/
  build-win-x64.bat
  build-win-arm64.bat
  install-to-user-path.bat
```

.NET 10 uses the XML-based `.slnx` solution format by default.

## Requirements

- .NET 10 SDK
- Git available on `PATH`

## Build

From the repository root:

```powershell
dotnet restore GitIgnoreZipper.slnx
dotnet build GitIgnoreZipper.slnx -c Release
```

## Build a self-contained Windows executable

For standard Intel/AMD Windows computers:

```bat
scripts\build-win-x64.bat
```

Output:

```text
publish\win-x64\GitIgnoreZipper.exe
```

For Windows on ARM:

```bat
scripts\build-win-arm64.bat
```

## Usage

Run from inside a Git repository:

```powershell
GitIgnoreZipper.exe
```

Create a named ZIP:

```powershell
GitIgnoreZipper.exe . project.zip
```

Choose source and destination:

```powershell
GitIgnoreZipper.exe "D:\Projects\MyApp" "D:\Backups\MyApp.zip"
```

Overwrite an existing ZIP:

```powershell
GitIgnoreZipper.exe . project.zip --overwrite
```

Use faster compression:

```powershell
GitIgnoreZipper.exe . project.zip --fast
```

Store files without compression:

```powershell
GitIgnoreZipper.exe . project.zip --store
```

Show help:

```powershell
GitIgnoreZipper.exe --help
```

## Important Git behaviour

Tracked files remain included even when a later `.gitignore` rule matches them. This is standard Git behaviour because `.gitignore` only affects untracked files.

To stop tracking a file while keeping the local copy:

```powershell
git rm --cached path\to\file
```
