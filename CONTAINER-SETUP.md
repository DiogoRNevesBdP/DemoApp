# Container Setup Guide

This application supports both **Docker** and **Podman** for running the SQL Server 2022 database container. The setup scripts automatically detect which container runtime you have installed.

## Supported Container Runtimes

### Docker Desktop
- **Website**: https://www.docker.com/products/docker-desktop
- **Windows Requirements**: Windows 10 64-bit: Pro, Enterprise, or Education (Build 19041 or higher)
- **Features**: GUI management, easy installation, built-in Kubernetes
- **Installation**: Download and install Docker Desktop, start the application

### Podman Desktop
- **Website**: https://podman-desktop.io/
- **Windows Requirements**: Windows 10/11 with WSL2
- **Features**: Daemonless architecture, rootless containers, OCI-compliant
- **Installation**: Download and install Podman Desktop

## Quick Start

### Automatic Detection
The setup scripts automatically detect your container runtime:

```powershell
# This works with both Docker and Podman
.\start-database.ps1
```

The script will:
1. Check for Docker first
2. If Docker is not available, check for Podman
3. Use the available runtime to start SQL Server 2022
4. Display which runtime was detected

### Manual Commands

#### Using Docker
```powershell
# Start with docker-compose
docker-compose up -d

# Or start manually
docker run -d `
  --name complaint-management-db `
  -e "ACCEPT_EULA=Y" `
  -e "SA_PASSWORD=YourStrong@Passw0rd" `
  -e "MSSQL_PID=Developer" `
  -p 1433:1433 `
  mcr.microsoft.com/mssql/server:2022-latest

# Stop
docker stop complaint-management-db

# View logs
docker logs -f complaint-management-db

# Remove container
docker rm complaint-management-db
```

#### Using Podman
```powershell
# Start with podman-compose (if installed)
podman-compose up -d

# Or start manually
podman run -d `
  --name complaint-management-db `
  -e "ACCEPT_EULA=Y" `
  -e "SA_PASSWORD=YourStrong@Passw0rd" `
  -e "MSSQL_PID=Developer" `
  -p 1433:1433 `
  mcr.microsoft.com/mssql/server:2022-latest

# Stop
podman stop complaint-management-db

# View logs
podman logs -f complaint-management-db

# Remove container
podman rm complaint-management-db
```

## Compose Files

### docker-compose.yml
Standard Docker Compose file with:
- SQL Server 2022 Developer Edition
- Port mapping: 1433:1433
- Persistent volume for data
- Health checks
- Network configuration

### podman-compose.yml
Podman-compatible compose file (simplified network driver configuration)

## Connection Details

Regardless of which container runtime you use:

- **Server**: `localhost,1433`
- **Username**: `sa`
- **Password**: `YourStrong@Passw0rd`
- **Database**: `ComplaintManagementDB` (created automatically on first run)

## Troubleshooting

### Neither Docker nor Podman detected
**Error**: "Neither Docker nor Podman is running"

**Solutions**:
1. Install Docker Desktop or Podman Desktop (see links above)
2. Start the desktop application
3. Wait for it to fully initialize (check system tray icon)
4. Run `.\start-database.ps1` again

### Docker: "Docker is not running"
**Solutions**:
1. Start Docker Desktop from Windows Start Menu
2. Wait for Docker icon in system tray to show "Docker Desktop is running"
3. Verify with: `docker info`

### Podman: "Podman machine not started"
**Solutions**:
1. Initialize Podman machine:
   ```powershell
   podman machine init
   podman machine start
   ```
2. Verify with: `podman info`

### Port 1433 already in use
**Error**: "Bind for 0.0.0.0:1433 failed: port is already allocated"

**Solutions**:
1. Check if SQL Server is already running locally:
   ```powershell
   Get-Process -Name sqlservr
   ```
2. Stop local SQL Server service:
   ```powershell
   Stop-Service MSSQLSERVER
   ```
3. Or change the port mapping in compose files (e.g., `1434:1433`)

### Container won't start
**Solutions**:
1. Check logs:
   ```powershell
   docker logs complaint-management-db
   # or
   podman logs complaint-management-db
   ```
2. Remove and recreate:
   ```powershell
   .\stop-database.ps1
   docker rm complaint-management-db  # or podman rm
   .\start-database.ps1
   ```
3. Pull fresh image:
   ```powershell
   docker pull mcr.microsoft.com/mssql/server:2022-latest
   # or
   podman pull mcr.microsoft.com/mssql/server:2022-latest
   ```

### SQL Server not accepting connections
**Symptoms**: Application can't connect to database

**Solutions**:
1. Wait 20-30 seconds after starting container (SQL Server initialization)
2. Check SQL Server is ready:
   ```powershell
   # Docker
   docker exec complaint-management-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT @@VERSION"

   # Podman
   podman exec complaint-management-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT @@VERSION"
   ```
3. Check firewall isn't blocking port 1433
4. Verify connection string in `Web.config`

## Useful Commands

### Status and Monitoring
```powershell
# List running containers
docker ps        # or: podman ps

# View all containers (including stopped)
docker ps -a     # or: podman ps -a

# Check resource usage
docker stats complaint-management-db
podman stats complaint-management-db

# View logs (real-time)
docker logs -f --tail 100 complaint-management-db
podman logs -f --tail 100 complaint-management-db
```

### Data Management
```powershell
# Backup volume
docker run --rm -v sqlserver-data:/data -v ${PWD}:/backup ubuntu tar czf /backup/sqlserver-backup.tar.gz /data

# List volumes
docker volume ls    # or: podman volume ls

# Inspect volume
docker volume inspect sqlserver-data
podman volume inspect sqlserver-data

# Remove volume (WARNING: deletes all data)
docker volume rm sqlserver-data
podman volume rm sqlserver-data
```

### Container Management
```powershell
# Restart container
docker restart complaint-management-db
podman restart complaint-management-db

# Execute command in container
docker exec -it complaint-management-db bash
podman exec -it complaint-management-db bash

# Connect to SQL Server inside container
docker exec -it complaint-management-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd
```

## Differences Between Docker and Podman

### Docker
- **Architecture**: Client-server with daemon
- **Root**: Requires daemon running as root
- **GUI**: Docker Desktop provides full GUI
- **Compatibility**: Industry standard, widest compatibility

### Podman
- **Architecture**: Daemonless, direct fork
- **Root**: Can run rootless containers
- **GUI**: Podman Desktop provides management interface
- **Compatibility**: OCI-compliant, Docker-compatible API

### Which Should You Use?

**Use Docker if**:
- You're already familiar with Docker
- Your team uses Docker
- You need Docker Desktop's GUI features
- You want the most widely-used solution

**Use Podman if**:
- You prefer daemonless architecture
- You want rootless container security
- You're in a Linux-heavy environment
- You want open-source alternative

**For this application**: Both work identically! The scripts handle everything automatically.

## Security Considerations

### Password
The default SA password (`YourStrong@Passw0rd`) is for **development only**.

For production:
1. Use a strong, unique password
2. Store in Azure Key Vault or similar
3. Use Windows Authentication if possible
4. Rotate passwords regularly

### Network
The container is exposed on `localhost:1433` only by default. To restrict further:
```yaml
# In compose files, change:
ports:
  - "127.0.0.1:1433:1433"  # Only localhost
```

### Volume Encryption
Consider encrypting the data volume in production environments.

## Performance Tips

### Resource Allocation
Adjust in Docker Desktop or Podman Desktop settings:
- **Memory**: Allocate at least 2GB for SQL Server
- **CPU**: At least 2 cores recommended
- **Disk**: SSD preferred for database volumes

### SQL Server Configuration
Inside the container, you can tune SQL Server:
```sql
-- Set max memory (in MB)
EXEC sp_configure 'max server memory', 2048;
RECONFIGURE;

-- Set max degree of parallelism
EXEC sp_configure 'max degree of parallelism', 4;
RECONFIGURE;
```

## Alternative: Local SQL Server

If you prefer not to use containers:

1. Install SQL Server 2022 Developer Edition locally
2. Create database: `ComplaintManagementDB`
3. Update connection string in `Web.config`:
   ```xml
   <connectionStrings>
     <add name="DefaultConnection"
          connectionString="Server=localhost;Database=ComplaintManagementDB;Integrated Security=true;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
4. Run the application - Entity Framework will create the schema

## Additional Resources

- [Docker Documentation](https://docs.docker.com/)
- [Podman Documentation](https://docs.podman.io/)
- [SQL Server on Docker](https://learn.microsoft.com/en-us/sql/linux/quickstart-install-connect-docker)
- [Docker vs Podman](https://www.redhat.com/en/topics/containers/what-is-podman)
