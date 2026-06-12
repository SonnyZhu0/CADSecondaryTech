Single-hand shortcut auto installer
==================================

Files
-----
1) install_singlehand_shortcuts.bat
   Windows installer entrypoint.

2) install_singlehand_shortcuts.sh
   Shell installer entrypoint for bash-compatible environments.

3) templates/acad_left.pgp
   Managed shortcut block for left mode.

4) templates/acad_right.pgp
   Managed shortcut block for right mode.

5) lisp/custom_cmd.lsp
   AutoLISP helpers for KH/KV/XL commands.

6) python/install_shortcuts.py
   Python caller example.

7) csharp/InstallShortcuts.cs
   C# caller example.
7) csharp/SingleHandShortcutInstaller.csproj
  C# complete project file.

8) csharp/Program.cs
  C# project entrypoint.

9) csharp/SingleHandShortcutInstaller.sln
  C# solution file for Visual Studio/VS Code.

Usage (BAT)
-----------
Default (left mode):
  install_singlehand_shortcuts.bat

Explicit left mode:
  install_singlehand_shortcuts.bat -ll

Right mode:
  install_singlehand_shortcuts.bat -rr

Explicit paths:
  install_singlehand_shortcuts.bat -rr --pgp "C:\Users\name\...\acad.pgp" --support "C:\Users\name\...\Support"

Usage (Shell)
-------------
Default (left mode):
  ./install_singlehand_shortcuts.sh

Right mode:
  ./install_singlehand_shortcuts.sh -rr

Explicit paths:
  ./install_singlehand_shortcuts.sh -ll --pgp /path/to/acad.pgp --support /path/to/Support

Python caller
-------------
  python install_shortcuts.py
  python install_shortcuts.py rr
  python install_shortcuts.py ll --pgp "C:\Users\name\...\acad.pgp"

C# caller
---------
  dotnet run -- ll
  dotnet run -- rr
  dotnet run -- rr "C:\Users\name\...\acad.pgp" "C:\Users\name\...\Support"

Switch mode (one-click)
-----------------------
  switch_mode.bat

Auto toggle with explicit paths:
  switch_mode.bat --pgp "C:\Users\name\...\acad.pgp" --support "C:\Users\name\...\Support"

Force left or right:
  switch_mode.bat --to-left
  switch_mode.bat --to-right

What installer does
-------------------
1) Resolves target mode: -ll or -rr, default is left mode.
2) Finds acad.pgp automatically (or uses --pgp).
3) Backs up acad.pgp with timestamp suffix.
4) Replaces previously managed SINGLEHAND_SHORTCUTS block.
5) Appends selected shortcut block (left or right).
6) Copies custom_cmd.lsp to Support directory.
7) Ensures acaddoc.lsp loads custom_cmd.lsp.

What switch_mode.bat does
-------------------------
1) Detects current mode from managed block marker in acad.pgp.
2) If current is LEFT, switches to RIGHT.
3) If current is RIGHT, switches to LEFT.
4) If no managed block exists yet, defaults to LEFT.
5) Calls install_singlehand_shortcuts.bat to apply changes.

After install
-------------
1) Start AutoCAD.
2) Run command: REINIT
3) Enable: PGP File
4) Verify KH/KV/XL helper commands are available.
