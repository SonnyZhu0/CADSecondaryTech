SingleHandShortcutInstaller (C#)
================================

Project files
-------------
1) SingleHandShortcutInstaller.csproj
2) Program.cs
3) SingleHandShortcutInstaller.sln

Purpose
-------
This console app invokes ../install_singlehand_shortcuts.bat.

Arguments
---------
1) Mode (optional): ll or rr
   - ll: install left mode (default)
   - rr: install right mode
2) acad.pgp path (optional)
3) Support path (optional)

Build and run
-------------
1) dotnet build
2) dotnet run -- ll
3) dotnet run -- rr
4) dotnet run -- rr "C:\Users\name\...\acad.pgp" "C:\Users\name\...\Support"

Publish single-file exe
-----------------------
1) dotnet publish -c Release

Output
------
bin\Release\net8.0\win-x64\publish\SingleHandShortcutInstaller.exe

Optional explicit publish command
---------------------------------
dotnet publish SingleHandShortcutInstaller.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false
