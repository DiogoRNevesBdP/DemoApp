# VS Code Setup Guide

This guide shows how to run the Complaint Management System in Visual Studio Code instead of Visual Studio.

## Prerequisites

### Required Software
1. **Visual Studio Code** - https://code.visualstudio.com/
2. **.NET Framework 4.8 Developer Pack** - https://dotnet.microsoft.com/download/dotnet-framework/net48
3. **MSBuild** (comes with Visual Studio Build Tools or .NET SDK)
4. **NuGet CLI** - https://www.nuget.org/downloads
5. **IIS Express** - https://www.microsoft.com/en-us/download/details.aspx?id=48264
6. **Container Runtime** - Docker Desktop or Podman Desktop

### VS Code Extensions
Install these extensions (VS Code will prompt you when you open the workspace):

- **C# Dev Kit** (`ms-dotnettools.csdevkit`) - Essential for C# development
- **C#** (`ms-dotnettools.csharp`) - C# language support
- **SQL Server (mssql)** (`ms-mssql.mssql`) - Database management
- **C# Extensions** - Optional but helpful

## Quick Start

### 0. Check Prerequisites (Optional but Recommended)

Run the setup checker to verify all tools are installed:
```powershell
.\setup-vscode.ps1
```

This script checks for:
- MSBuild (Visual Studio Build Tools)
- NuGet CLI
- IIS Express
- .NET Framework 4.8
- Container Runtime (Docker or Podman)

### 1. Open in VS Code

Option A - Open workspace file:
```powershell
code ComplaintManagement.code-workspace
```

Option B - Open folder:
```powershell
code .
```

VS Code will prompt you to install recommended extensions - click **Install All**.

### 2. Start the Database

Use the built-in task or terminal:

**Using VS Code Task** (recommended):
- Press `Ctrl+Shift+P`
- Type "Tasks: Run Task"
- Select "start-database"

**Using Terminal**:
```powershell
.\start-database.ps1
```

Wait for "SQL Server should be ready now" message.

### 3. Build the Solution

**Using VS Code Task**:
- Press `Ctrl+Shift+B` (default build task)
- Or press `Ctrl+Shift+P` → "Tasks: Run Build Task"

**Using Terminal**:
```powershell
# Restore NuGet packages first
nuget restore ComplaintManagement.sln

# Build
msbuild ComplaintManagement.sln /p:Configuration=Debug
```

### 4. Run the Application

**Option A - Using IIS Express (Recommended)**:
```powershell
# Start IIS Express
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5000
```

Then open browser to: http://localhost:5000

**Option B - Using VS Code Task**:
- Press `Ctrl+Shift+P`
- Type "Tasks: Run Task"
- Select "start-iisexpress"

**Option C - Create a simple web server script**:
```powershell
# run-app.ps1
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PSScriptRoot\ComplaintManagement.Web" /port:5000
```

### 5. Stop the Application

- Press `Ctrl+C` in the terminal running IIS Express
- Or close the terminal

## VS Code Tasks

Available tasks (press `Ctrl+Shift+P` → "Tasks: Run Task"):

- **build** - Build the solution (default: `Ctrl+Shift+B`)
- **clean** - Clean build artifacts
- **rebuild** - Clean and rebuild
- **restore** - Restore NuGet packages
- **start-database** - Start SQL Server container
- **stop-database** - Stop SQL Server container
- **start-iisexpress** - Start IIS Express web server

## Debugging in VS Code

### Attach to IIS Express

1. Start IIS Express (using task or manually)
2. Press `F5` or go to Run and Debug (`Ctrl+Shift+D`)
3. Select "Attach to IIS Express"
4. Set breakpoints in your code
5. Trigger the code path in the browser

### Note about .NET Framework Debugging

VS Code debugging for .NET Framework is more limited than Visual Studio. For best debugging experience:

1. Use `Console.WriteLine()` or logging (the app has log4net configured)
2. Check logs in `ComplaintManagement.Web\Logs\`
3. Use browser dev tools for frontend debugging
4. Consider using Visual Studio for complex debugging scenarios

## Terminal Commands

### Build and Run
```powershell
# Full workflow
nuget restore ComplaintManagement.sln
msbuild ComplaintManagement.sln /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5000
```

### Database Management
```powershell
# Start database
.\start-database.ps1

# Stop database
.\stop-database.ps1

# Check database logs
podman logs -f complaint-management-db
# or
docker logs -f complaint-management-db
```

### Clean Build
```powershell
# Clean solution
msbuild ComplaintManagement.sln /t:Clean

# Or manually delete bin/obj folders
Remove-Item -Recurse -Force .\ComplaintManagement.Web\bin\
Remove-Item -Recurse -Force .\ComplaintManagement.Web\obj\
```

## Recommended VS Code Settings

Create or update `.vscode/settings.json`:

```json
{
  "files.exclude": {
    "**/bin": true,
    "**/obj": true,
    "**/.vs": true,
    "**/packages": false
  },
  "search.exclude": {
    "**/bin": true,
    "**/obj": true,
    "**/packages": true
  },
  "omnisharp.enableMsBuildLoadProjectsOnDemand": false,
  "omnisharp.enableRoslynAnalyzers": true,
  "omnisharp.useModernNet": false
}
```

## Tips for VS Code Development

### 1. Integrated Terminal
- Open with `` Ctrl+` ``
- Run PowerShell commands directly
- Multiple terminals for database, build, and run

### 2. File Navigation
- `Ctrl+P` - Quick file open
- `Ctrl+Shift+F` - Search across files
- `F12` - Go to definition
- `Alt+F12` - Peek definition

### 3. Code Editing
- `Ctrl+.` - Quick fixes and refactoring
- `F2` - Rename symbol
- `Ctrl+K Ctrl+C` - Comment
- `Ctrl+K Ctrl+U` - Uncomment

### 4. View Logs
- Logs are in `ComplaintManagement.Web\Logs\`
- Open in VS Code with syntax highlighting
- Use extension like "Log File Highlighter" for better readability

### 5. Database Management
- Use "SQL Server (mssql)" extension
- Connect to `localhost,1433`
- Username: `sa`, Password: `YourStrong@Passw0rd`
- View tables, run queries, see data

## Differences from Visual Studio

### Advantages of VS Code
- ✅ Lighter weight and faster startup
- ✅ Better Git integration
- ✅ More customizable
- ✅ Cross-platform (if you switch to .NET Core later)
- ✅ Integrated terminal
- ✅ Better Markdown editing

### Advantages of Visual Studio
- ✅ Better .NET Framework debugging
- ✅ Visual designers for forms/WPF
- ✅ Built-in IIS Express integration
- ✅ Better IntelliSense for ASP.NET MVC
- ✅ NuGet Package Manager GUI
- ✅ Solution Explorer with more features

### Recommendation
- **Development**: VS Code works great for this project
- **Debugging complex issues**: Switch to Visual Studio
- **Quick edits and exploration**: VS Code is faster

## Troubleshooting

### "MSBuild not found"
Install Visual Studio Build Tools:
```powershell
# Check if MSBuild is in PATH
msbuild /version

# If not found, add to PATH or use full path
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" ComplaintManagement.sln
```

### "NuGet not found"
Download NuGet.exe and add to PATH:
```powershell
# Download
Invoke-WebRequest -Uri https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile nuget.exe

# Use directly
.\nuget.exe restore ComplaintManagement.sln
```

### IIS Express Port Already in Use
Change port in the run command:
```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5001
```

### C# Extension Not Working
1. Reload VS Code (`Ctrl+Shift+P` → "Reload Window")
2. Check OmniSharp log (Output panel → OmniSharp Log)
3. Try disabling/re-enabling C# extension
4. Install .NET SDK if prompted

### Build Errors
```powershell
# Clean and rebuild
msbuild ComplaintManagement.sln /t:Clean
msbuild ComplaintManagement.sln /t:Restore
msbuild ComplaintManagement.sln /t:Rebuild /p:Configuration=Debug
```

## Alternative: Using .NET CLI

If you have .NET SDK installed, you can also use:
```powershell
# Restore and build
dotnet restore ComplaintManagement.sln
dotnet build ComplaintManagement.sln
```

Note: This project targets .NET Framework 4.8, so some `dotnet` commands may not work. MSBuild is the primary build tool.

## Quick Reference Commands

```powershell
# Start everything
.\start-database.ps1
nuget restore ComplaintManagement.sln
msbuild ComplaintManagement.sln /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5000

# Stop everything
# Ctrl+C in IIS Express terminal
.\stop-database.ps1

# View logs
Get-Content -Path ".\ComplaintManagement.Web\Logs\application-$(Get-Date -Format 'yyyyMMdd').log" -Wait -Tail 50
```

## Next Steps

1. Open `ComplaintManagement.code-workspace` in VS Code
2. Install recommended extensions
3. Start database with task or script
4. Build with `Ctrl+Shift+B`
5. Run with IIS Express
6. Open http://localhost:5000
7. Login with demo credentials (see QUICKSTART.md)

Enjoy coding in VS Code! 🎉
