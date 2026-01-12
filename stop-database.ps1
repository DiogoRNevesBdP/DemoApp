# Stop SQL Server container
Write-Host "Stopping SQL Server container..." -ForegroundColor Yellow

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Detect container runtime (Docker or Podman)
$containerRuntime = $null
$composeCommand = $null

# Check for Docker
if (Get-Command docker -ErrorAction SilentlyContinue) {
    $dockerInfo = docker info 2>&1
    if ($LASTEXITCODE -eq 0) {
        $containerRuntime = "docker"
        if (Get-Command docker-compose -ErrorAction SilentlyContinue) {
            $composeCommand = "docker-compose"
        } elseif ((docker compose version 2>&1) -and $LASTEXITCODE -eq 0) {
            $composeCommand = "docker compose"
        }
    }
}

# Check for Podman if Docker not found
if (-not $containerRuntime) {
    if (Get-Command podman -ErrorAction SilentlyContinue) {
        $podmanInfo = podman info 2>&1
        if ($LASTEXITCODE -eq 0) {
            $containerRuntime = "podman"
            if (Get-Command podman-compose -ErrorAction SilentlyContinue) {
                $composeCommand = "podman-compose"
            }
        }
    }
}

if (-not $containerRuntime) {
    Write-Host "Error: Neither Docker nor Podman is available." -ForegroundColor Red
    exit 1
}

# Stop the container
if ($composeCommand) {
    Write-Host "Using $composeCommand..." -ForegroundColor Cyan
    if ($composeCommand -eq "docker compose") {
        & docker compose down
    } else {
        & $composeCommand down
    }
} else {
    # Fallback: Stop container directly
    Write-Host "Using $containerRuntime..." -ForegroundColor Cyan
    & $containerRuntime stop complaint-management-db
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nSQL Server container stopped successfully!" -ForegroundColor Green
} else {
    Write-Host "`nError stopping SQL Server container." -ForegroundColor Red
}
