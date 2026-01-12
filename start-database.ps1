# Start SQL Server 2022 in Docker or Podman container
Write-Host "Starting SQL Server 2022 container..." -ForegroundColor Green

# Detect container runtime (Docker or Podman)
$containerRuntime = $null
$composeCommand = $null

# Check for Docker
if (Get-Command docker -ErrorAction SilentlyContinue) {
    $dockerInfo = docker info 2>&1
    if ($LASTEXITCODE -eq 0) {
        $containerRuntime = "docker"
        # Check for docker-compose or docker compose
        if (Get-Command docker-compose -ErrorAction SilentlyContinue) {
            $composeCommand = "docker-compose"
        } elseif ((docker compose version 2>&1) -and $LASTEXITCODE -eq 0) {
            $composeCommand = "docker compose"
        }
        Write-Host "Detected: Docker" -ForegroundColor Cyan
    }
}

# Check for Podman if Docker not found or not running
if (-not $containerRuntime) {
    if (Get-Command podman -ErrorAction SilentlyContinue) {
        $podmanInfo = podman info 2>&1
        if ($LASTEXITCODE -eq 0) {
            $containerRuntime = "podman"
            if (Get-Command podman-compose -ErrorAction SilentlyContinue) {
                $composeCommand = "podman-compose"
            }
            Write-Host "Detected: Podman" -ForegroundColor Cyan
        }
    }
}

# Exit if neither Docker nor Podman is available
if (-not $containerRuntime) {
    Write-Host "Error: Neither Docker nor Podman is running." -ForegroundColor Red
    Write-Host "Please install and start one of the following:" -ForegroundColor Yellow
    Write-Host "  - Docker Desktop: https://www.docker.com/products/docker-desktop" -ForegroundColor Yellow
    Write-Host "  - Podman Desktop: https://podman-desktop.io/" -ForegroundColor Yellow
    exit 1
}

# Navigate to the solution directory
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Start the container using compose if available, otherwise use direct commands
if ($composeCommand) {
    Write-Host "Using $composeCommand..." -ForegroundColor Cyan
    if ($composeCommand -eq "docker compose") {
        & docker compose up -d
    } else {
        & $composeCommand up -d
    }
} else {
    # Fallback: Use direct container commands without compose
    Write-Host "Compose not available, using direct $containerRuntime commands..." -ForegroundColor Cyan

    $containerName = "complaint-management-db"
    $imageName = "mcr.microsoft.com/mssql/server:2022-latest"
    $password = "YourStrong@Passw0rd"

    # Check if container already exists
    $existingContainer = & $containerRuntime ps -a --filter "name=$containerName" --format "{{.Names}}"

    if ($existingContainer -eq $containerName) {
        Write-Host "Container already exists, starting it..." -ForegroundColor Yellow
        & $containerRuntime start $containerName
    } else {
        Write-Host "Creating new container..." -ForegroundColor Yellow
        & $containerRuntime run -d `
            --name $containerName `
            -e "ACCEPT_EULA=Y" `
            -e "SA_PASSWORD=$password" `
            -e "MSSQL_PID=Developer" `
            -p 1433:1433 `
            -v sqlserver-data:/var/opt/mssql `
            --restart unless-stopped `
            $imageName
    }
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nSQL Server container started successfully!" -ForegroundColor Green
    Write-Host "Container Runtime: $containerRuntime" -ForegroundColor Cyan
    Write-Host "`nConnection Details:" -ForegroundColor Yellow
    Write-Host "  Server: localhost,1433"
    Write-Host "  Username: sa"
    Write-Host "  Password: YourStrong@Passw0rd"
    Write-Host "  Database: ComplaintManagementDB (will be created on first run)"
    Write-Host "`nWaiting for SQL Server to be ready..." -ForegroundColor Yellow

    # Wait for SQL Server to be ready
    Start-Sleep -Seconds 20

    Write-Host "`nSQL Server should be ready now. You can now run the application." -ForegroundColor Green
    Write-Host "The database will be automatically created when you first run the application." -ForegroundColor Cyan
    Write-Host "`nUseful commands:" -ForegroundColor Yellow
    Write-Host "  Stop:  $containerRuntime stop complaint-management-db"
    Write-Host "  Start: $containerRuntime start complaint-management-db"
    Write-Host "  Logs:  $containerRuntime logs -f complaint-management-db"
} else {
    Write-Host "`nError starting SQL Server container." -ForegroundColor Red
    exit 1
}
