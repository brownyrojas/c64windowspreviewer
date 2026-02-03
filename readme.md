
# Unregister the old version first (to be safe): 
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe /u "C:\utils\c64preview\C64PreviewHandler.dll"


C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe /codebase "C:\utils\c64preview\C64PreviewHandler.dll"

# delete current thumbnails
del /f /s /q %LocalAppData%\Microsoft\Windows\Explorer\thumbcache_*.db

# registry registration
[HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Approved]
"{8B5B0F07-0414-4B7F-982F-9CBFB71F424A}"="C64 Preview Handler"
"{065795D5-E60B-4A50-9D93-5CA9BDFAC7B6}"="C64 Thumbnail Handler"

# Unlock network files
Get-ChildItem -Recurse | Unblock-File