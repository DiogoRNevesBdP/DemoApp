# Setup script for VS Code development
Write-Host "Complaint Management System - VS Code Setup" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Check Visual Studio Build Tools / MSBuild
Write-Host "Checking for MSBuild..." -ForegroundColor Yellow
$msbuildFound = $false
$msbuildLocations = @(
    "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
)

foreach ($path in $msbuildLocations) {
    if (Test-Path $path) {
        Write-Host "  ✓ MSBuild found: $path" -ForegroundColor Green
        $msbuildFound = $true
        & $path /version | Select-Object -First 1
        break
    }
}

if (-not $msbuildFound) {
    if (Get-Command msbuild -ErrorAction SilentlyContinue) {
        Write-Host "  ✓ MSBuild found in PATH" -ForegroundColor Green
        msbuild /version | Select-Object -First 1
    } else {
        Write-Host "  ✗ MSBuild not found!" -ForegroundColor Red
        Write-Host "    Install Visual Studio Build Tools: https://visualstudio.microsoft.com/downloads/" -ForegroundColor Yellow
    }
}

Write-Host ""

# Check NuGet
Write-Host "Checking for NuGet..." -ForegroundColor Yellow
if (Test-Path ".\nuget.exe") {
    Write-Host "  ✓ NuGet found locally" -ForegroundColor Green
} elseif (Get-Command nuget -ErrorAction SilentlyContinue) {
    Write-Host "  ✓ NuGet found in PATH" -ForegroundColor Green
} else {
    Write-Host "  ℹ NuGet not found - will download automatically when needed" -ForegroundColor Cyan
}

Write-Host ""

# Check IIS Express
Write-Host "Checking for IIS Express..." -ForegroundColor Yellow
$iisPath = "C:\Program Files\IIS Express\iisexpress.exe"
if (Test-Path $iisPath) {
    Write-Host "  ✓ IIS Express found" -ForegroundColor Green
    & $iisPath /? | Select-Object -First 1
} else {
    Write-Host "  ✗ IIS Express not found!" -ForegroundColor Red
    Write-Host "    Download: https://www.microsoft.com/en-us/download/details.aspx?id=48264" -ForegroundColor Yellow
}

Write-Host ""

# Check .NET Framework
Write-Host "Checking for .NET Framework 4.8..." -ForegroundColor Yellow
$netPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
if (Test-Path $netPath) {
    Write-Host "  ✓ .NET Framework found: $netPath" -ForegroundColor Green
} else {
    Write-Host "  ✗ .NET Framework 4.8 not found!" -ForegroundColor Red
    Write-Host "    Download: https://dotnet.microsoft.com/download/dotnet-framework/net48" -ForegroundColor Yellow
}

Write-Host ""

# Check Container Runtime
Write-Host "Checking for Container Runtime..." -ForegroundColor Yellow
$containerRuntime = $null

if (Get-Command docker -ErrorAction SilentlyContinue) {
    $dockerInfo = docker info 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ✓ Docker found and running" -ForegroundColor Green
        docker --version
        $containerRuntime = "docker"
    } else {
        Write-Host "  ⚠ Docker installed but not running" -ForegroundColor Yellow
    }
}

if (Get-Command podman -ErrorAction SilentlyContinue) {
    $podmanInfo = podman info 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ✓ Podman found and running" -ForegroundColor Green
        podman --version
        $containerRuntime = "podman"
    } else {
        Write-Host "  ⚠ Podman installed but not running" -ForegroundColor Yellow
    }
}

if (-not $containerRuntime) {
    Write-Host "  ✗ No container runtime found!" -ForegroundColor Red
    Write-Host "    Install Docker Desktop: https://www.docker.com/products/docker-desktop" -ForegroundColor Yellow
    Write-Host "    Or Podman Desktop: https://podman-desktop.io/" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "=============================================" -ForegroundColor Cyan

# Summary
Write-Host ""
Write-Host "Setup Summary:" -ForegroundColor Cyan
$allGood = $msbuildFound -and (Test-Path $iisPath) -and (Test-Path $netPath) -and $containerRuntime

if ($allGood) {
    Write-Host "✓ All prerequisites are installed!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "  1. Start database: .\start-database.ps1" -ForegroundColor White
    Write-Host "  2. Run application: .\run-app.ps1" -ForegroundColor White
    Write-Host "  3. Open browser: http://localhost:5000" -ForegroundColor White
} else {
    Write-Host "⚠ Some prerequisites are missing. Please install them and run this script again." -ForegroundColor Yellow
}

Write-Host ""
