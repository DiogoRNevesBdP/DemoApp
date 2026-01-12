# Test container runtime detection
Write-Host "Testing Container Runtime Detection..." -ForegroundColor Cyan
Write-Host ""

# Check for Docker
Write-Host "Checking for Docker..." -ForegroundColor Yellow
if (Get-Command docker -ErrorAction SilentlyContinue) {
    Write-Host "  [OK] Docker command found" -ForegroundColor Green
    $dockerInfo = docker info 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  [OK] Docker is running" -ForegroundColor Green
        docker --version
    } else {
        Write-Host "  [ERROR] Docker is installed but not running" -ForegroundColor Red
    }
} else {
    Write-Host "  [ERROR] Docker not found" -ForegroundColor Red
}

Write-Host ""

# Check for Podman
Write-Host "Checking for Podman..." -ForegroundColor Yellow
if (Get-Command podman -ErrorAction SilentlyContinue) {
    Write-Host "  [OK] Podman command found" -ForegroundColor Green
    $podmanInfo = podman info 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  [OK] Podman is running" -ForegroundColor Green
        podman --version
    } else {
        Write-Host "  [ERROR] Podman is installed but not running" -ForegroundColor Red
    }
} else {
    Write-Host "  [ERROR] Podman not found" -ForegroundColor Red
}

Write-Host ""

# Check for Docker Compose
Write-Host "Checking for Compose tools..." -ForegroundColor Yellow
if (Get-Command docker-compose -ErrorAction SilentlyContinue) {
    Write-Host "  [OK] docker-compose found" -ForegroundColor Green
    docker-compose --version
}
if ((docker compose version 2>&1) -and $LASTEXITCODE -eq 0) {
    Write-Host "  [OK] docker compose (plugin) found" -ForegroundColor Green
}
if (Get-Command podman-compose -ErrorAction SilentlyContinue) {
    Write-Host "  [OK] podman-compose found" -ForegroundColor Green
    podman-compose --version
}

Write-Host ""
Write-Host "Detection test complete!" -ForegroundColor Cyan
