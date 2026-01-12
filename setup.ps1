# Complete Setup Script for Complaint Management System
# This script will set up everything needed to run the application

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Complaint Management System - Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Check prerequisites
Write-Host "[1/5] Checking prerequisites..." -ForegroundColor Yellow

# Check Docker
Write-Host "  Checking Docker..." -NoNewline
$dockerRunning = docker info 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) {
    Write-Host " NOT RUNNING" -ForegroundColor Red
    Write-Host ""
    Write-Host "ERROR: Docker is not running." -ForegroundColor Red
    Write-Host "Please start Docker Desktop and run this script again." -ForegroundColor Yellow
    Write-Host ""
    pause
    exit 1
}
Write-Host " OK" -ForegroundColor Green

# Check .NET Framework 4.8
Write-Host "  Checking .NET Framework 4.8..." -NoNewline
$dotnetVersion = Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\' | Get-ItemPropertyValue -Name Release -ErrorAction SilentlyContinue
if ($dotnetVersion -ge 528040) {
    Write-Host " OK" -ForegroundColor Green
} else {
    Write-Host " NOT FOUND" -ForegroundColor Red
    Write-Host ""
    Write-Host "WARNING: .NET Framework 4.8 may not be installed." -ForegroundColor Yellow
    Write-Host "Download from: https://dotnet.microsoft.com/download/dotnet-framework/net48" -ForegroundColor Yellow
    Write-Host ""
    $continue = Read-Host "Continue anyway? (y/n)"
    if ($continue -ne 'y') {
        exit 1
    }
}

# Check Visual Studio or MSBuild
Write-Host "  Checking build tools..." -NoNewline
$msbuildPath = & "C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe -errorAction SilentlyContinue 2>$null
if (-not $msbuildPath) {
    # Try fallback path
    $msbuildPath = "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
    if (-not (Test-Path $msbuildPath)) {
        Write-Host " NOT FOUND" -ForegroundColor Red
        Write-Host ""
        Write-Host "WARNING: MSBuild not found. Please build solution in Visual Studio." -ForegroundColor Yellow
        $msbuildPath = $null
    } else {
        Write-Host " OK" -ForegroundColor Green
    }
} else {
    Write-Host " OK" -ForegroundColor Green
}

Write-Host ""

# Start SQL Server
Write-Host "[2/5] Starting SQL Server container..." -ForegroundColor Yellow
docker-compose up -d

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to start SQL Server container." -ForegroundColor Red
    exit 1
}

Write-Host "  Waiting for SQL Server to be ready..." -NoNewline
Start-Sleep -Seconds 5

# Check SQL Server health
$maxAttempts = 12
$attempt = 0
$ready = $false

while ($attempt -lt $maxAttempts -and -not $ready) {
    $health = docker inspect --format='{{.State.Health.Status}}' complaint-management-db 2>$null
    if ($health -eq "healthy") {
        $ready = $true
        Write-Host " OK" -ForegroundColor Green
    } else {
        Write-Host "." -NoNewline
        Start-Sleep -Seconds 5
        $attempt++
    }
}

if (-not $ready) {
    Write-Host " TIMEOUT" -ForegroundColor Red
    Write-Host "SQL Server is taking longer than expected. Check with: docker logs complaint-management-db" -ForegroundColor Yellow
    Write-Host "You can still try running the application - it may be ready soon." -ForegroundColor Yellow
}

Write-Host ""

# Restore NuGet packages
Write-Host "[3/5] Restoring NuGet packages..." -ForegroundColor Yellow
Set-Location "ComplaintManagement.Web"

if (Get-Command nuget -ErrorAction SilentlyContinue) {
    nuget restore ..\ComplaintManagement.sln
} else {
    Write-Host "  NuGet CLI not found. Packages will be restored by Visual Studio." -ForegroundColor Yellow
}

Set-Location $scriptPath
Write-Host ""

# Build solution
Write-Host "[4/5] Building solution..." -ForegroundColor Yellow

if ($msbuildPath) {
    & $msbuildPath ComplaintManagement.sln /p:Configuration=Debug /v:minimal

    if ($LASTEXITCODE -eq 0) {
        Write-Host "  Build successful!" -ForegroundColor Green
    } else {
        Write-Host "  Build failed. Please check errors above." -ForegroundColor Red
        Write-Host "  You can also build in Visual Studio." -ForegroundColor Yellow
    }
} else {
    Write-Host "  Skipping build - please build in Visual Studio" -ForegroundColor Yellow
}

Write-Host ""

# Summary
Write-Host "[5/5] Setup complete!" -ForegroundColor Green
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Open ComplaintManagement.sln in Visual Studio" -ForegroundColor White
Write-Host "2. Press F5 to run the application" -ForegroundColor White
Write-Host "3. Browser will open to http://localhost:5000" -ForegroundColor White
Write-Host "4. Login with demo credentials:" -ForegroundColor White
Write-Host ""
Write-Host "   Admin:      admin / Admin@123" -ForegroundColor Yellow
Write-Host "   Validator:  validator1 / Validator@123" -ForegroundColor Yellow
Write-Host "   Legal:      legal1 / Legal@123" -ForegroundColor Yellow
Write-Host "   Manager:    legalmanager / Manager@123" -ForegroundColor Yellow
Write-Host ""
Write-Host "Database Connection:" -ForegroundColor Cyan
Write-Host "  Server: localhost,1433" -ForegroundColor White
Write-Host "  User:   sa" -ForegroundColor White
Write-Host "  Pass:   YourStrong@Passw0rd" -ForegroundColor White
Write-Host "  DB:     ComplaintManagementDB (auto-created)" -ForegroundColor White
Write-Host ""
Write-Host "Useful Commands:" -ForegroundColor Cyan
Write-Host "  Stop database:    .\stop-database.ps1" -ForegroundColor White
Write-Host "  View logs:        docker logs complaint-management-db" -ForegroundColor White
Write-Host "  Check status:     docker ps" -ForegroundColor White
Write-Host ""
Write-Host "Documentation:" -ForegroundColor Cyan
Write-Host "  Quick Start:      QUICKSTART.md" -ForegroundColor White
Write-Host "  Full Readme:      README.md" -ForegroundColor White
Write-Host "  Deployment:       DEPLOYMENT.md" -ForegroundColor White
Write-Host "  Project Structure: PROJECT-STRUCTURE.md" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
