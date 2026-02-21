# Run this script as Administrator on the target client computer
$dllname = "C64PreviewHandler.dll"

# Destination where the DLL will be placed
$installPath = "C:\utils\c64preview\"

# Source build path (adjust as needed). Use single quotes to avoid escaping complexity.
$sourcePath = '\\TRUENASN5\center\C64\VSProjects\C64PreviewHandler\C64PreviewHandler\bin\Debug\'

Write-Host "--- Starting C64 Handler Deployment ---" -ForegroundColor Cyan

# Ensure running as admin
if (-not ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error "This script must be run as Administrator. Exiting."
    exit 1
}

# Ensure install directory exists
if (-not (Test-Path $installPath)) {
    Write-Host "Creating install directory: $installPath"
    New-Item -ItemType Directory -Path $installPath -Force | Out-Null
}

$dllPath = Join-Path $installPath $dllname

# Find regasm (handle 64/32-bit variations)
function Get-RegAsmPath {
    $paths = @(
        "$env:windir\Microsoft.NET\Framework64\v4.0.30319\regasm.exe",
        "$env:windir\Microsoft.NET\Framework\v4.0.30319\regasm.exe"
    )
    foreach ($p in $paths) { if (Test-Path $p) { return $p } }
    return $null
}

$regasm = Get-RegAsmPath
if (-not $regasm) {
    Write-Error "regasm.exe not found on this machine. Ensure .NET Framework is installed."
    exit 1
}

# 1. Unregister if it exists
if (Test-Path $dllPath) {
    Write-Host "Unregistering old version..."
    & $regasm /u "$dllPath" 2>$null
}

# 2. Kill locking processes (this will temporarily close Explorer)
Write-Host "Stopping Explorer and preview hosts to release file locks..."
Stop-Process -Name "prevhost" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "dllhost" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "explorer" -Force -ErrorAction SilentlyContinue

# 3. Wait for locks to release
Start-Sleep -Seconds 2

# 4. Copy new DLL(s)
Write-Host "Copying new DLL(s) to destination: $installPath"
$dllFiles = Get-ChildItem -Path $sourcePath -Filter "*.dll" -ErrorAction SilentlyContinue
if (-not $dllFiles) {
    Write-Error "No DLLs found in source path: $sourcePath"
    # Attempt to restart explorer before exiting
    Start-Process "explorer.exe"
    exit 1
}

foreach ($file in $dllFiles) {
    Copy-Item -Path $file.FullName -Destination $installPath -Force
}

# 5. Register new DLL
Write-Host "Registering new version..."
if (-not (Test-Path $dllPath)) {
    Write-Error "Expected DLL not found at $dllPath"
} else {
    & $regasm /codebase "$dllPath"
}

# 6. Clear Thumbnails Cache (Optional but helpful)
Write-Host "Clearing Thumbnail Cache..."
Remove-Item "$env:LocalAppData\Microsoft\Windows\Explorer\thumbcache_*.db" -Force -ErrorAction SilentlyContinue

# 7. Restart Explorer
Write-Host "Restarting Explorer..."
Start-Process "explorer.exe"

Write-Host "--- Deployment Complete! ---" -ForegroundColor Green
