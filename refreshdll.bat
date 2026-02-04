:: This file is excluded since deploy.ps1 already takes care of installing 
@echo off
:: 1. Unregister the old DLL
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe /u "C:\utils\c64preview\C64PreviewHandler.dll"

:: 2. Kill the processes that lock Shell extensions
taskkill /f /im explorer.exe
taskkill /f /im prevhost.exe
taskkill /f /im dllhost.exe

:: 3. Wait a second for processes to die
timeout /t 2 >nul

:: 4. NOW you can copy/overwrite your DLL
copy /y "\\TRUENASN5\center\C64\VSProjects\C64PreviewHandler\C64PreviewHandler\bin\Debug\C64PreviewHandler.dll" "C:\utils\c64preview\C64PreviewHandler.dll"

:: 5. Re-register the new version
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe /codebase "C:\utils\c64preview\C64PreviewHandler.dll"

:: 6. Restart Explorer
start explorer.exe
echo Done!