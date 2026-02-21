
# C64 Windows Previewer

This project provides Windows Explorer preview and thumbnail support for Commodore 64 graphic formats. It is implemented as COM preview/thumbnail handlers using `SharpShell` and is built for `.NET Framework 4.8` with C# 7.3.

Key goals
- Provide in-Explorer preview panes for C64 image files
- Generate Explorer thumbnails with a clean badge and nearest-neighbor scaling
- Support common C64 image/layout formats used by artists and archive collections

Supported formats
- `*.prg` — PRG-wrapped resources 
- `*.bin` — Raw binary Koala-like files 
- `*.koa`, `*.kla` — Koala Painter files (canonical Koala layout is supported; both raw and PRG-wrapped forms are handled)

Project layout
- `C64PreviewHandler.cs` — COM Preview handler registration and shell bridge
- `C64ThumbnailHandler.cs` — COM Thumbnail handler registration and thumbnail generation logic
- `C64PreviewControl.cs` — WinForms control used as the preview surface
- `C64Renderer.cs` — Rendering logic for PRG, BIN and Koala (`RenderPrg`, `RenderBin`, `RenderKoa`)
- `deploy.ps1` — Deployment helper script to install / upgrade the handler on a Windows client

Build
- Open the solution in Visual Studio targeting `.NET Framework 4.8` and build normally.
- The project depends on `SharpShell` for easy COM registration and preview host integration.

Automated deployment
- Use the included `deploy.ps1` script. Run it as Administrator and update the `$sourcePath` and `$installPath` at the top if needed. The script:
- Verifies elevation
- Finds an appropriate `regasm.exe` (64/32-bit)
- Unregisters any existing DLL
- Stops Explorer/preview hosts to release locks
- Copies new DLL(s) to the install folder
- Registers the DLL with `/codebase`
- Clears thumbnail cache and restarts Explorer 
 
Installation (manual)
1. Unregister existing DLL (if previously installed):
   - `regasm.exe /u "C:\utils\c64preview\C64PreviewHandler.dll"` (use the `regasm` matching the machine's Framework/bitness)
2. Copy the built `C64PreviewHandler.dll` to your chosen install folder (example: `C:\utils\c64preview\`).
3. Register the DLL with COM (run as Administrator):
   - `regasm.exe /codebase "C:\utils\c64preview\C64PreviewHandler.dll"`
4. Clear thumbnail cache (optional but recommended):
   - Delete `%LocalAppData%\Microsoft\Windows\Explorer\thumbcache_*.db` and restart Explorer


Upgrading / troubleshooting notes
- Always run the installer or `deploy.ps1` as Administrator.
- If thumbnails/preview don't update after registering, clear the thumbnail cache and restart Explorer.
- If Explorer reports the preview handler is not loading, ensure the GUIDs in `C64PreviewHandler.cs` and `C64ThumbnailHandler.cs` match the values you registered. (reg file content, when installing manually, should match the GUIDs in the source code)
- The thumbnail handler detects Koala files by canonical size (10001 bytes raw or 10003 bytes with a 2-byte PRG load address) and also registers `*.koa`/`*.kla` extensions so Explorer can load previews by file type.

Development notes
- The code uses `unsafe` blocks to write pixels directly into a `Bitmap` for performance. Build with the project option to allow unsafe code.
- Keep `RenderPrg` and `RenderBin` intact — these are intentionally preserved to support legacy file layouts.

Contributing
- Fork, create a feature branch, and open a pull request. Provide sample test files if you add or change supported formats.

License
- Add your chosen license here or in a `LICENSE` file.

License
- This project is released under the GNU General Public License v3.0 (GPLv3). See the `LICENSE` file in the repository for the full text.

Provenance and copyright
- Much of the code in this repository was produced with the assistance of an AI tool under the direction of the repository owner. The repository owner asserts copyright and applies the GPLv3 to this project. If you were not the author of specific code contributed by others, verify and obtain any necessary permissions before relicensing.
- Recommended header for source files:

  ```
  // Copyright (C) YEAR YOUR NAME
  // This file is part of C64 Windows Previewer and is licensed under GPLv3.
  ```

If you have contributions from others, consider adding a `CONTRIBUTING.md` and a Developer Certificate of Origin (DCO) or Contributor License Agreement (CLA) to make contributor licensing explicit.

Contact
- Repository: https://github.com/brownyrojas/c64windowspreviewer

Third-party components
- This project depends on the following third-party library:
  - `SharpShell` (NuGet package `SharpShell` v2.7.2) — MIT License
    - License text is included at `third_party/SHARPSHELL_LICENSE.md`.

When distributing compiled binaries that include `SharpShell` DLLs, include this repository's `third_party/` folder or otherwise provide the SharpShell MIT license text to recipients as required by the MIT license.


