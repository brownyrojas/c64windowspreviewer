# Run this script as Administrator on the target client computer
$dllname = "C64PreviewHandler.dll"

$installPath = "C:\utils\c64preview\"
$sourcePath = ""\\TRUENASN5\center\C64\VSProjects\C64PreviewHandler\C64PreviewHandler\bin\Debug\""

Write-Host "--- Starting C64 Handler Deployment ---" -ForegroundColor Cyan

$dllPath = $installPath + $dllname
# 1. Unregister if it exists
if (Test-Path $dllPath) {
    Write-Host "Unregistering old version..."
    & "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe" /u $dllPath
}

# 2. Kill locking processes
Write-Host "Killing Explorer and Preview Hosts to release file locks..."
Stop-Process -Name "explorer" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "prevhost" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "dllhost" -Force -ErrorAction SilentlyContinue

# 3. Wait for locks to release
Start-Sleep -Seconds 2

# 4. Copy new DLL
Write-Host "Copying new DLL to destination..."
Copy-Item -Path $sourcePath + "*.dll" -Destination $installPath -Force

# 5. Register new DLL
Write-Host "Registering new version..."
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\regasm.exe" /codebase $dllPath

# 6. Clear Thumbnails Cache (Optional but helpful)
Write-Host "Clearing Thumbnail Cache..."
Remove-Item "$env:LocalAppData\Microsoft\Windows\Explorer\thumbcache_*.db" -Force -ErrorAction SilentlyContinue

# 7. Restart Explorer
Write-Host "Restarting Explorer..."
Start-Process "explorer.exe"

Write-Host "--- Deployment Complete! ---" -ForegroundColor Green