# Complaint Management System

A comprehensive .NET 4.8 MVC application for managing complaints against supervised financial entities (banks) for a Central Bank.

## Overview

This application manages the complete lifecycle of customer complaints from initial import through validation, legal analysis, manager approval, and administrative response.

### Key Features

- **Role-Based Workflow**: Different teams handle different stages of complaint processing
- **Complete Audit Trail**: All actions are logged in complaint history
- **Automated Import**: External API integration for complaint import
- **Containerized Database**: SQL Server 2022 running in Docker or Podman for easy setup
- **No JavaScript Framework**: Pure server-side rendering with Razor views

## Quick Links

- **[Quick Start Guide](QUICKSTART.md)** - Get running in 5 minutes
- **[VS Code Setup Guide](VSCODE-SETUP.md)** - Run in Visual Studio Code instead of Visual Studio
- **[VS Code Quick Reference](VSCODE-REFERENCE.md)** - Commands, shortcuts, and tips for VS Code
- **[Container Setup Guide](CONTAINER-SETUP.md)** - Docker/Podman setup and troubleshooting
- **[Deployment Guide](DEPLOYMENT.md)** - Production deployment instructions
- **[Project Structure](PROJECT-STRUCTURE.md)** - Code organization and architecture

## Architecture

### Technology Stack

- **Framework**: .NET Framework 4.8
- **Web Framework**: ASP.NET MVC 5.2.9
- **ORM**: Entity Framework 6.4.4
- **Database**: Microsoft SQL Server 2022 (Docker)
- **Authentication**: Forms Authentication
- **Logging**: log4net 2.0.15
- **Frontend**: Razor Views + Bootstrap 5.3.0

### User Roles

1. **Admin** - System administration, user management, full system visibility
2. **Validation Team Member** - Initial complaint validation
3. **Legal Team Member** - Technical legal analysis
4. **Legal Manager** - Approval/rejection of legal analysis
5. **Administrative Team Member** - Customer response handling

## Database Schema

### Main Entities

- **Users** - System users with roles and team assignments
- **Teams** - Organizational teams (Validation, Legal, Administrative)
- **Complaints** - Customer complaints with full workflow tracking
- **ComplaintHistory** - Audit trail of all actions
- **SupervisedEntities** - Banks and financial institutions being supervised

## Setup Instructions

### Prerequisites

**Option A: Visual Studio** (Full IDE)
1. **Visual Studio 2019 or later** with .NET Framework 4.8
2. **IIS Express** (included with Visual Studio)

**Option B: VS Code** (Lightweight Editor - [Setup Guide](VSCODE-SETUP.md))
1. **Visual Studio Code** with C# Dev Kit extension
2. **MSBuild** (Visual Studio Build Tools)
3. **IIS Express** (separate download)
4. **NuGet CLI**

**Both Options Need:**
- **Container Runtime** - Choose one:
  - **Docker Desktop** for Windows (https://www.docker.com/products/docker-desktop)
  - **Podman Desktop** for Windows (https://podman-desktop.io/)
- **Windows 10/11** or Windows Server 2016+

### Step 1: Start the Database

The setup script automatically detects whether you have Docker or Podman installed.

**Test your container runtime first** (optional):
```powershell
.\test-container-runtime.ps1
```

**Start the database**:
1. Open PowerShell in the solution directory
2. Run the database startup script:
   ```powershell
   .\start-database.ps1
   ```
3. The script will:
   - Detect Docker or Podman automatically
   - Pull SQL Server 2022 image if needed
   - Start the container with proper configuration
   - Wait for SQL Server to be ready (about 20-30 seconds)

**Note**: The script works with both Docker and Podman - no configuration needed!

See [CONTAINER-SETUP.md](CONTAINER-SETUP.md) for detailed container setup and troubleshooting.

### Step 2: Restore NuGet Packages

```powershell
cd ComplaintManagement.Web
nuget restore
```

Or in Visual Studio:
- Right-click solution → Restore NuGet Packages

### Step 3: Build the Solution

```powershell
msbuild ComplaintManagement.sln /p:Configuration=Debug
```

Or in Visual Studio:
- Press `Ctrl+Shift+B` or Build → Build Solution

### Step 4: Run the Application

**Option A: Visual Studio**
1. Set `ComplaintManagement.Web` as startup project
2. Press `F5` to run with debugging

**Option B: IIS Express Command Line**
```powershell
cd ComplaintManagement.Web
"C:\Program Files\IIS Express\iisexpress.exe" /path:"%CD%" /port:5000
```

### Step 5: Access the Application

1. Open browser to `http://localhost:5000`
2. Use demo credentials to login (see Login Credentials section)

## Configuration

### Database Connection

Edit `Web.config` if you need to change database settings:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=localhost,1433;Database=ComplaintManagementDB;User Id=sa;Password=YourStrong@Passw0rd;MultipleActiveResultSets=true;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### External API Configuration

Configure the complaint import API URL in `Web.config`:

```xml
<appSettings>
  <add key="ComplaintImportApiUrl" value="http://external-api.example.com/api/complaints" />
</appSettings>
```

## Login Credentials

### Default Users (Username / Password)

| Role | Username | Password | Team |
|------|----------|----------|------|
| Administrator | admin | Admin@123 | - |
| Validation Team | validator1 | Validator@123 | Validation Team |
| Validation Team | validator2 | Validator@123 | Validation Team |
| Legal Analyst | legal1 | Legal@123 | Legal Team |
| Legal Analyst | legal2 | Legal@123 | Legal Team |
| Legal Manager | legalmanager | Manager@123 | Legal Team |
| Administrative | admin1 | Admin@123 | Administrative Team |
| Administrative | admin2 | Admin@123 | Administrative Team |

## Workflow Process

### 1. Import (Automated)
- Complaints are imported from external system via API
- Status: **Imported**

### 2. Validation (Business Team)
- Validation team reviews customer data and metadata
- Can approve → sends to legal analysis
- Can reject → closes complaint
- Status: **Under Validation**

### 3. Legal Analysis (Legal Team)
- Legal analyst performs technical legal review
- Documents findings and recommendations
- Status: **Under Legal Analysis**

### 4. Manager Approval (Legal Manager)
- Manager reviews legal analysis
- Can approve → sends to administrative team
- Can reject → returns to legal team for revision
- Status: **Awaiting Manager Approval**

### 5. Administrative Response (Admin Team)
- Drafts response to customer
- Sends email response
- Status: **Under Administrative Review** → **Response Sent**

### 6. Closure
- Complaint is closed after response sent
- Status: **Closed**

## Features by Role

### Admin Dashboard
- System statistics
- All complaints overview
- User management (create, edit, activate/deactivate)
- Team management
- View all complaint details

### Team Member Screens
- My complaints list (filtered by team/role)
- Complaint details with workflow history
- Action buttons based on current status and role
- Complete assigned workflow steps

### Complaint Management
- Full audit trail with history
- Status tracking with visual indicators
- Team assignment
- Document notes at each stage
- Workflow enforcement (can't skip steps)

## Database Management

### Stop the Database
```powershell
.\stop-database.ps1
```

### Reset the Database
```powershell
.\stop-database.ps1
docker volume rm demoapp_sqlserver-data
.\start-database.ps1
```

### Access Database Directly
Use SQL Server Management Studio (SSMS) or Azure Data Studio:
- **Server**: localhost,1433
- **Authentication**: SQL Server Authentication
- **Username**: sa
- **Password**: YourStrong@Passw0rd
- **Database**: ComplaintManagementDB

## Development Notes

### Seed Data
The database is automatically seeded with:
- 3 teams (Validation, Legal, Administrative)
- 8 demo users across all roles
- 4 supervised entities (sample banks)
- 3 sample complaints in various stages

### Entity Framework
- Database is created automatically on first run
- Uses Code First approach
- Initializer: `CreateDatabaseIfNotExists`

### Adding New Features

To add supervised entities:
```csharp
// Via Admin interface (future enhancement)
// Or manually in database or DbInitializer.cs
```

To add new users:
- Login as admin
- Navigate to Manage Users
- Click "Create New User"
- Fill in details and assign to team

## Troubleshooting

### Container Runtime Issues
1. **Check if Docker or Podman is running**:
   ```powershell
   docker ps    # For Docker
   podman ps    # For Podman
   ```
2. **Start your container runtime**:
   - Docker: Launch Docker Desktop
   - Podman: Start Podman Desktop or Podman Machine
3. **Verify the setup script detected the runtime**:
   - Re-run `.\start-database.ps1` - it will show which runtime it detected

### Database Connection Issues
1. Check container is running: `docker ps` or `podman ps`
2. Check SQL Server logs:
   ```powershell
   docker logs complaint-management-db
   # or
   podman logs complaint-management-db
   ```
3. Verify connection string in Web.config
4. Test connection with SSMS/Azure Data Studio (localhost,1433)
5. Ensure SQL Server has had time to start (wait 20-30 seconds)

### Application Won't Start
1. Check IIS Express is not already running on port 5000
2. Rebuild solution: `msbuild /t:Rebuild`
3. Clear bin and obj folders
4. Restore NuGet packages

### Login Issues
1. Check database was seeded properly
2. Verify Users table has records: `SELECT * FROM Users`
3. Use exact credentials (case-sensitive)

### Port Conflicts
If port 5000 is in use, edit `.vs\config\applicationhost.config`:
```xml
<binding protocol="http" bindingInformation="*:5001:localhost" />
```

## API Integration

### External Complaint Import

The system expects JSON format:
```json
[
  {
    "ReferenceId": "EXT-001",
    "CustomerName": "John Doe",
    "CustomerIdDocument": "12345678",
    "CustomerEmail": "john@example.com",
    "CustomerPhone": "+1234567890",
    "EntityCode": "BNK001",
    "EntityName": "Sample Bank",
    "Description": "Complaint description",
    "Category": "Service Quality",
    "ReceivedDate": "2026-01-08T10:00:00"
  }
]
```

### Scheduled Import Task

To set up automated import:
1. Use Windows Task Scheduler
2. Create task to call import endpoint
3. Or implement as Windows Service using `ComplaintImportService`

## Logging

The application uses log4net for comprehensive logging to local files in the `Logs` directory.

### Log Files

All log files are located in `ComplaintManagement.Web\Logs\`:

1. **application-YYYYMMDD.log** - General application logs
   - Application startup/shutdown
   - User actions and workflow operations
   - Business logic execution
   - Rolling file: Daily rotation, keeps 10 backups

2. **errors-YYYYMMDD.log** - Error and exception logs only
   - Application errors and exceptions
   - Stack traces for debugging
   - Rolling file: Daily rotation, keeps 10 backups

3. **audit-YYYYMMDD.log** - Security and compliance audit trail
   - User logins/logouts
   - Workflow state changes
   - Administrative actions
   - Rolling file: Daily rotation, keeps 30 backups

4. **performance-YYYYMMDD.log** - Performance metrics
   - Operation execution times
   - API call durations
   - Database query performance
   - Rolling file: Daily rotation, keeps 7 backups

5. **Console output** - Development debugging (when running in Debug mode)

### Log Levels

- **DEBUG** - Detailed diagnostic information
- **INFO** - General informational messages
- **WARN** - Warning messages for potentially harmful situations
- **ERROR** - Error events that might still allow the application to continue
- **FATAL** - Severe error events that will presumably lead the application to abort

### Configuration

Log configuration is in `log4net.config`. You can adjust:
- Log levels per logger
- File paths and sizes
- Rolling policies (by size/date)
- Log format patterns

### Viewing Logs

During development:
- Logs are written to `ComplaintManagement.Web\Logs\`
- Real-time console output in Visual Studio Output window
- Use tools like Notepad++, Tail, or Visual Studio Code to view logs

In production/IIS:
- Configure appropriate file permissions for the Logs directory
- Ensure IIS application pool identity can write to Logs folder
- Consider log rotation and archival strategy

### Troubleshooting

If logs are not being created:
1. Check that `log4net.config` is copied to output directory
2. Verify Logs directory exists and has write permissions
3. Check IIS application pool identity has permission to write to Logs folder
4. Review Windows Event Viewer for any log4net initialization errors

## Interview Evaluation Points

This application demonstrates:

### Technical Skills
- ✓ .NET Framework 4.8 MVC architecture
- ✓ Entity Framework Code First
- ✓ Database design and relationships
- ✓ Forms Authentication
- ✓ Role-based authorization
- ✓ Repository/Service pattern
- ✓ Docker containerization
- ✓ Comprehensive logging with log4net

### Business Logic
- ✓ Complex workflow implementation
- ✓ State machine pattern
- ✓ Audit trail
- ✓ Multi-team coordination
- ✓ Data validation

### Best Practices
- ✓ Separation of concerns (Models, Views, Controllers, Services)
- ✓ ViewModels for data transfer
- ✓ Input validation
- ✓ Error handling
- ✓ Security (password hashing, CSRF protection)
- ✓ Responsive UI with Bootstrap

## Support

For issues or questions during the interview:
1. Check this README
2. Review code comments
3. Check browser console for errors
4. Review application logs in `Logs` directory
5. Review SQL Server logs: `docker logs complaint-management-db`

## License

This is a demonstration application for interview purposes.

---

**Version**: 1.0.0
**Date**: January 2026
**Author**: Central Bank Development Team
