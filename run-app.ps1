# Run the Complaint Management application
Write-Host "Starting Complaint Management System..." -ForegroundColor Green
Write-Host ""

# Find MSBuild
$msbuildPath = $null
$msbuildLocations = @(
    "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files\MSBuild\Current\Bin\MSBuild.exe"
)

foreach ($path in $msbuildLocations) {
    if (Test-Path $path) {
        $msbuildPath = $path
        break
    }
}

if (-not $msbuildPath) {
    # Try to find in PATH
    if (Get-Command msbuild -ErrorAction SilentlyContinue) {
        $msbuildPath = "msbuild"
    } else {
        Write-Host "Error: MSBuild not found. Please install Visual Studio or Build Tools." -ForegroundColor Red
        Write-Host "Download: https://visualstudio.microsoft.com/downloads/" -ForegroundColor Yellow
        exit 1
    }
}

# Find NuGet
$nugetPath = $null
$nugetLocations = @(
    ".\nuget.exe",
    "$env:LOCALAPPDATA\Microsoft\dotnet\nuget.exe",
    "C:\Program Files\NuGet\nuget.exe"
)

foreach ($path in $nugetLocations) {
    if (Test-Path $path) {
        $nugetPath = $path
        break
    }
}

if (-not $nugetPath) {
    # Try to find in PATH
    if (Get-Command nuget -ErrorAction SilentlyContinue) {
        $nugetPath = "nuget"
    } else {
        Write-Host "NuGet not found. Downloading..." -ForegroundColor Yellow
        Invoke-WebRequest -Uri "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe" -OutFile ".\nuget.exe"
        $nugetPath = ".\nuget.exe"
        Write-Host "NuGet downloaded successfully." -ForegroundColor Green
    }
}

# Check if build is needed
$dllPath = "ComplaintManagement.Web\bin\ComplaintManagement.Web.dll"
if (-not (Test-Path $dllPath)) {
    Write-Host "Building application..." -ForegroundColor Yellow
    Write-Host "Restoring NuGet packages..." -ForegroundColor Gray
    & $nugetPath restore ComplaintManagement.sln

    Write-Host "Building solution..." -ForegroundColor Gray
    & $msbuildPath ComplaintManagement.sln /p:Configuration=Debug /consoleloggerparameters:NoSummary

    if ($LASTEXITCODE -ne 0) {
        Write-Host "Build failed!" -ForegroundColor Red
        exit 1
    }
    Write-Host "Build successful!" -ForegroundColor Green
    Write-Host ""
}# Start IIS Express
$port = 5000
$appPath = Join-Path $PSScriptRoot "ComplaintManagement.Web"

Write-Host "Starting IIS Express..." -ForegroundColor Cyan
Write-Host "Application: $appPath" -ForegroundColor Gray
Write-Host "URL: http://localhost:$port" -ForegroundColor Gray
Write-Host ""
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""

# Start IIS Express
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$appPath /port:$port

# Cleanup on exit
Write-Host "`nApplication stopped." -ForegroundColor Yellow
