param(
    [string]$Version = "1.0.0",
    [string]$OutputDir = ".\Release\K-WinMod"
)

$ErrorActionPreference = "Stop"

Write-Host "=== Building K-WinMod v$Version Release ===" -ForegroundColor Green

$binDir = Join-Path $OutputDir "bin"
$logsDir = Join-Path $OutputDir "Logs"

# 1. Clean previous output
if (Test-Path $OutputDir) {
    Write-Host "Cleaning previous release folder: $OutputDir" -ForegroundColor Yellow
    Remove-Item -Path $OutputDir -Recurse -Force
}

New-Item -ItemType Directory -Path $binDir -Force | Out-Null
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null

# 2. Publish WinUI 3 Core Application into bin/
$binDirAbs = [System.IO.Path]::GetFullPath($binDir).TrimEnd('\') + '\'
Write-Host "Publishing WinUI 3 Core application (win-x64 Release)..." -ForegroundColor Cyan
dotnet publish "MyTool.csproj" -c Release -p:Platform=x64 -p:AssemblyName=K-WinMod.Core -p:PublishTrimmed=false -p:PublishProfile="Properties\PublishProfiles\win-x64.pubxml" -p:PublishDir="$binDirAbs"
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

# Ensure XBF compiled XAML files are present in bin/
$objReleaseDir = "obj\x64\Release\net8.0-windows10.0.19041.0\win-x64"
if (-not (Test-Path (Join-Path $binDir "App.xbf")) -and (Test-Path (Join-Path $objReleaseDir "App.xbf"))) {
    Copy-Item -Path (Join-Path $objReleaseDir "App.xbf") -Destination $binDir -Force
}
$objPagesDir = Join-Path $objReleaseDir "Pages"
$binPagesDir = Join-Path $binDir "Pages"
if ((Test-Path $objPagesDir) -and (-not (Test-Path $binPagesDir) -or (Get-ChildItem $binPagesDir -Filter "*.xbf").Count -eq 0)) {
    New-Item -ItemType Directory -Path $binPagesDir -Force | Out-Null
    Copy-Item -Path (Join-Path $objPagesDir "*.xbf") -Destination $binPagesDir -Force
}
$binAssetsDir = Join-Path $binDir "Assets"
if ((Test-Path "Assets") -and -not (Test-Path $binAssetsDir)) {
    New-Item -ItemType Directory -Path $binAssetsDir -Force | Out-Null
    Copy-Item -Path "Assets\*" -Destination $binAssetsDir -Force
}

# 3. Clean debug symbols (.pdb) and any dev Logs from bin/
Get-ChildItem -Path $binDir -Recurse -Filter "*.pdb" | Remove-Item -Force
$binLogs = Join-Path $binDir "Logs"
if (Test-Path $binLogs) {
    Remove-Item -Path $binLogs -Recurse -Force
}

# 4. Verify K-WinMod.Core.exe exists
$coreExe = Join-Path $binDir "K-WinMod.Core.exe"
if (-not (Test-Path $coreExe)) {
    throw "Could not find K-WinMod.Core.exe in $binDir"
}

# 5. Compile lightweight root Launcher (K-WinMod.exe)
Write-Host "Compiling root K-WinMod.exe launcher..." -ForegroundColor Cyan
$cscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $cscPath)) {
    throw "Could not find C# compiler at $cscPath"
}

$launcherOut = Join-Path $OutputDir "K-WinMod.exe"
& $cscPath /nologo /optimize+ /target:winexe /win32icon:"Assets\KWinModLogo.ico" /out:$launcherOut "Installer\Launcher.cs"
if ($LASTEXITCODE -ne 0) {
    throw "Launcher compilation failed with exit code $LASTEXITCODE"
}

Write-Host ""
Write-Host "=== Clean Release Package Ready! ===" -ForegroundColor Green
Write-Host "Location: $OutputDir"
Write-Host "  - K-WinMod.exe (Root Launcher)"
Write-Host "  - bin\         (Runtime & Core Application)"
Write-Host "  - Logs\        (Log Output Directory)"

# 6. Optional: Build Inno Setup installer if ISCC.exe is installed
$isccPaths = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe"
)
$iscc = $isccPaths | Where-Object { Test-Path $_ } | Select-Object -First 1
if ($iscc) {
    Write-Host ""
    Write-Host "Inno Setup detected! Building Setup.exe..." -ForegroundColor Cyan
    & $iscc "/DMyAppVersion=$Version" "/DSourceDir=$OutputDir" "Installer\setup.iss"
} else {
    Write-Host ""
    Write-Host "Tip: Install Inno Setup 6 to also generate K-WinMod-Setup.exe using Installer\setup.iss." -ForegroundColor DarkGray
}
