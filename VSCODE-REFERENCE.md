# Quick Reference - VS Code

## One-Line Commands

```powershell
# Complete setup and run
.\setup-vscode.ps1; .\start-database.ps1; .\run-app.ps1

# Start fresh
.\stop-database.ps1; Remove-Item -Recurse -Force ComplaintManagement.Web\bin\,ComplaintManagement.Web\obj\; .\start-database.ps1; .\run-app.ps1
```

## Essential Scripts

| Script | Purpose | Usage |
|--------|---------|-------|
| `setup-vscode.ps1` | Check prerequisites | `.\setup-vscode.ps1` |
| `start-database.ps1` | Start SQL Server (Docker/Podman) | `.\start-database.ps1` |
| `stop-database.ps1` | Stop SQL Server | `.\stop-database.ps1` |
| `run-app.ps1` | Build and run application | `.\run-app.ps1` |

## VS Code Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+B` | Build solution |
| `Ctrl+Shift+P` | Command palette |
| `` Ctrl+` `` | Toggle terminal |
| `Ctrl+P` | Quick open file |
| `F12` | Go to definition |
| `Ctrl+.` | Quick fix |

## VS Code Tasks

Access via `Ctrl+Shift+P` → "Tasks: Run Task"

- **build** - Build solution
- **clean** - Clean build artifacts
- **rebuild** - Clean and rebuild
- **restore** - Restore NuGet packages
- **run-app** - Build and start IIS Express
- **start-database** - Start SQL Server
- **stop-database** - Stop SQL Server

## Container Commands

```powershell
# Check running containers
podman ps       # or: docker ps

# View database logs
podman logs -f complaint-management-db
docker logs -f complaint-management-db

# Stop container
podman stop complaint-management-db
docker stop complaint-management-db

# Remove container
podman rm complaint-management-db
docker rm complaint-management-db
```

## Build Commands

```powershell
# Restore packages
nuget restore ComplaintManagement.sln
# Or: .\nuget.exe restore ComplaintManagement.sln

# Build
msbuild ComplaintManagement.sln /p:Configuration=Debug

# Clean
msbuild ComplaintManagement.sln /t:Clean

# Rebuild
msbuild ComplaintManagement.sln /t:Rebuild
```

## Run Application

```powershell
# Simple run
.\run-app.ps1

# Manual IIS Express
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5000

# Different port
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5001
```

## View Logs

```powershell
# Today's application log
$date = Get-Date -Format "yyyyMMdd"
Get-Content ".\ComplaintManagement.Web\Logs\application-$date.log" -Wait -Tail 50

# Today's error log
Get-Content ".\ComplaintManagement.Web\Logs\errors-$date.log" -Wait -Tail 50

# Search all logs
Select-String -Path ".\ComplaintManagement.Web\Logs\*.log" -Pattern "ERROR"
```

## Login Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `Admin@123` |
| Validator | `validator1` | `Validator@123` |
| Legal Analyst | `legal1` | `Legal@123` |
| Legal Manager | `legalmanager` | `Manager@123` |
| Admin Staff | `admin1` | `Admin@123` |

## URLs

- **Application**: http://localhost:5000
- **Database**: localhost,1433 (sa / YourStrong@Passw0rd)

## Troubleshooting

```powershell
# Check prerequisites
.\setup-vscode.ps1

# Reset database
.\stop-database.ps1
podman rm complaint-management-db  # or: docker rm
.\start-database.ps1

# Clean build
Remove-Item -Recurse -Force ComplaintManagement.Web\bin\,ComplaintManagement.Web\obj\
msbuild ComplaintManagement.sln /t:Rebuild

# Kill IIS Express
Get-Process iisexpress | Stop-Process -Force

# Check ports
netstat -ano | findstr :5000
netstat -ano | findstr :1433
```

## File Locations

```
ComplaintManagement.Web\
├── Controllers\          # MVC Controllers
├── Models\              # Entity Framework models
├── Views\               # Razor views
├── Services\            # Business logic
├── Data\                # Database context
├── Logs\                # Application logs
│   ├── application-YYYYMMDD.log
│   ├── errors-YYYYMMDD.log
│   ├── audit-YYYYMMDD.log
│   └── performance-YYYYMMDD.log
├── Web.config           # App configuration
└── log4net.config       # Logging configuration
```

## Common Issues

**"MSBuild not found"**
→ Install Visual Studio Build Tools

**"NuGet not found"**
→ `run-app.ps1` downloads it automatically

**"IIS Express not found"**
→ Install from: https://www.microsoft.com/en-us/download/details.aspx?id=48264

**"Port 5000 already in use"**
→ `Get-Process iisexpress | Stop-Process -Force`

**"Cannot connect to database"**
→ Wait 20-30 seconds after starting container

**"Proxy authentication required"** (Podman)
→ Configure proxy in Podman settings

## Documentation

- **[VSCODE-SETUP.md](VSCODE-SETUP.md)** - Complete VS Code setup guide
- **[QUICKSTART.md](QUICKSTART.md)** - 5-minute quick start
- **[CONTAINER-SETUP.md](CONTAINER-SETUP.md)** - Docker/Podman details
- **[README.md](README.md)** - Full documentation
