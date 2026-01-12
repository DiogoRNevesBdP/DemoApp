# IIS Deployment Guide

## Deploying Complaint Management System to IIS

This guide covers deploying the application to IIS for production or testing environments.

### Prerequisites

1. **Windows Server 2016+** or **Windows 10/11 Pro**
2. **IIS 10.0+** with ASP.NET 4.8
3. **.NET Framework 4.8** installed
4. **SQL Server 2022** (Docker or standalone)

### Step 1: Install IIS and ASP.NET

#### Enable IIS on Windows

**Windows Server:**
```powershell
# Run as Administrator
Install-WindowsFeature -name Web-Server -IncludeManagementTools
Install-WindowsFeature Web-Asp-Net45
```

**Windows 10/11:**
1. Control Panel → Programs → Turn Windows features on or off
2. Check:
   - Internet Information Services
   - Internet Information Services → World Wide Web Services → Application Development Features → ASP.NET 4.8
   - Internet Information Services → Web Management Tools → IIS Management Console

### Step 2: Install .NET Framework 4.8

Download and install from:
https://dotnet.microsoft.com/download/dotnet-framework/net48

### Step 3: Prepare the Application

#### Option A: Build in Visual Studio

1. Open solution in Visual Studio
2. Right-click `ComplaintManagement.Web` project
3. Select **Publish**
4. Choose **Folder** as publish target
5. Set publish folder: `C:\inetpub\ComplaintManagement`
6. Click **Publish**

#### Option B: Build with MSBuild

```powershell
# Navigate to solution folder
cd C:\Users\bpu051810\source\repos\DemoApp

# Build for release
msbuild ComplaintManagement.sln /p:Configuration=Release /p:DeployOnBuild=true /p:PublishProfile=FolderProfile

# Copy to IIS folder
xcopy /s /y ComplaintManagement.Web\bin\Release\Publish\* C:\inetpub\ComplaintManagement\
```

### Step 4: Configure IIS

#### Create Application Pool

```powershell
# Run as Administrator
Import-Module WebAdministration

# Create Application Pool
New-WebAppPool -Name "ComplaintManagementPool"

# Configure Application Pool
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name "managedRuntimeVersion" -value "v4.0"
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name "managedPipelineMode" -value "Integrated"
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name "enable32BitAppOnWin64" -value $false
```

#### Create Website

```powershell
# Create Website
New-Website -Name "ComplaintManagement" `
    -PhysicalPath "C:\inetpub\ComplaintManagement" `
    -ApplicationPool "ComplaintManagementPool" `
    -Port 80

# Or if port 80 is taken, use different port:
New-Website -Name "ComplaintManagement" `
    -PhysicalPath "C:\inetpub\ComplaintManagement" `
    -ApplicationPool "ComplaintManagementPool" `
    -Port 8080
```

#### Using IIS Manager GUI

1. Open **IIS Manager** (inetmgr)
2. Right-click **Sites** → **Add Website**
3. Fill in:
   - **Site name**: ComplaintManagement
   - **Application pool**: ComplaintManagementPool
   - **Physical path**: C:\inetpub\ComplaintManagement
   - **Port**: 80 (or 8080)
4. Click **OK**

### Step 5: Configure Permissions

```powershell
# Grant IIS_IUSRS access to application folder
icacls "C:\inetpub\ComplaintManagement" /grant "IIS_IUSRS:(OI)(CI)F" /T

# Grant application pool identity access
icacls "C:\inetpub\ComplaintManagement" /grant "IIS APPPOOL\ComplaintManagementPool:(OI)(CI)F" /T
```

### Step 6: Update Web.config for Production

Edit `C:\inetpub\ComplaintManagement\Web.config`:

```xml
<configuration>
  <connectionStrings>
    <!-- Update with production SQL Server -->
    <add name="DefaultConnection"
         connectionString="Server=PROD-SQL-SERVER;Database=ComplaintManagementDB;User Id=appuser;Password=SECURE_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=True"
         providerName="System.Data.SqlClient" />
  </connectionStrings>

  <system.web>
    <!-- Set to Off in production -->
    <customErrors mode="On" defaultRedirect="~/Error">
      <error statusCode="404" redirect="~/Error/NotFound" />
      <error statusCode="500" redirect="~/Error/ServerError" />
    </customErrors>

    <!-- Disable debug mode -->
    <compilation debug="false" targetFramework="4.8" />
  </system.web>
</configuration>
```

### Step 7: Configure Database Access

#### If using Docker SQL Server on same machine:

Connection string remains similar:
```
Server=localhost,1433;Database=ComplaintManagementDB;...
```

#### If using separate SQL Server:

1. Ensure SQL Server allows remote connections
2. Configure firewall to allow port 1433
3. Update connection string with server name/IP
4. Create database login for application:

```sql
-- On SQL Server
CREATE LOGIN [ComplaintApp] WITH PASSWORD = 'SecurePassword123!';
USE ComplaintManagementDB;
CREATE USER [ComplaintApp] FOR LOGIN [ComplaintApp];
ALTER ROLE db_owner ADD MEMBER [ComplaintApp];
```

### Step 8: Test the Deployment

1. Open browser to `http://localhost` or `http://your-server-name`
2. Should see login page
3. Test login with demo credentials
4. Verify database connectivity

### Step 9: SSL/HTTPS Configuration (Recommended)

#### Create Self-Signed Certificate (Testing)

```powershell
# Create certificate
$cert = New-SelfSignedCertificate -DnsName "complaint-management.local" -CertStoreLocation "cert:\LocalMachine\My"

# Bind to IIS
New-WebBinding -Name "ComplaintManagement" -Protocol "https" -Port 443 -SslFlags 0

# Associate certificate
$binding = Get-WebBinding -Name "ComplaintManagement" -Protocol "https"
$binding.AddSslCertificate($cert.Thumbprint, "my")
```

#### Production Certificate

1. Obtain SSL certificate from CA (Let's Encrypt, DigiCert, etc.)
2. Import certificate to Local Machine → Personal store
3. Bind in IIS Manager:
   - Select site → Bindings → Add
   - Type: https, Port: 443
   - Select certificate
   - OK

### Step 10: Enable Windows Authentication (Optional)

If you want to use Windows/Active Directory authentication:

```xml
<!-- Web.config -->
<system.web>
  <authentication mode="Windows" />
</system.web>
```

```powershell
# Enable Windows Authentication in IIS
Set-WebConfigurationProperty -filter /system.webServer/security/authentication/windowsAuthentication -name enabled -value true -PSPath IIS:\ -location "ComplaintManagement"
Set-WebConfigurationProperty -filter /system.webServer/security/authentication/anonymousAuthentication -name enabled -value false -PSPath IIS:\ -location "ComplaintManagement"
```

### Troubleshooting

#### Error 500.19 - Configuration Error

**Problem**: IIS can't read Web.config
**Solution**:
```powershell
# Install URL Rewrite module (if needed)
# https://www.iis.net/downloads/microsoft/url-rewrite

# Verify ASP.NET is registered
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\aspnet_regiis.exe -i
```

#### Error 503 - Service Unavailable

**Problem**: Application pool stopped
**Solution**:
```powershell
Start-WebAppPool -Name "ComplaintManagementPool"

# Check event log for crash reasons
Get-EventLog -LogName Application -Source "ASP.NET*" -Newest 10
```

#### Database Connection Failed

**Problem**: Can't connect to SQL Server
**Solution**:
1. Test connection string with SQL Server Management Studio
2. Verify SQL Server service is running
3. Check firewall rules
4. Verify user permissions

#### Permission Denied Errors

**Problem**: IIS can't access files
**Solution**:
```powershell
# Reset permissions
icacls "C:\inetpub\ComplaintManagement" /reset /T
icacls "C:\inetpub\ComplaintManagement" /grant "IIS_IUSRS:(OI)(CI)F" /T
icacls "C:\inetpub\ComplaintManagement" /grant "IIS APPPOOL\ComplaintManagementPool:(OI)(CI)F" /T
```

### Performance Tuning

#### Application Pool Settings

```powershell
# Increase queue length
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name queueLength -value 5000

# Set idle timeout (minutes)
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name processModel.idleTimeout -value "00:20:00"

# Enable recycling
Set-ItemProperty IIS:\AppPools\ComplaintManagementPool -name recycling.periodicRestart.time -value "1.05:00:00"
```

#### Enable Output Caching

```xml
<!-- Web.config -->
<system.webServer>
  <caching>
    <profiles>
      <add extension=".css" policy="CacheUntilChange" kernelCachePolicy="CacheUntilChange" />
      <add extension=".js" policy="CacheUntilChange" kernelCachePolicy="CacheUntilChange" />
      <add extension=".png" policy="CacheUntilChange" kernelCachePolicy="CacheUntilChange" />
    </profiles>
  </caching>
</system.webServer>
```

### Monitoring

#### Enable Application Insights (Optional)

Add to Web.config:
```xml
<configuration>
  <system.diagnostics>
    <trace autoflush="true">
      <listeners>
        <add name="appInsights" type="Microsoft.ApplicationInsights.TraceListener.ApplicationInsightsTraceListener, Microsoft.ApplicationInsights.TraceListener" />
      </listeners>
    </trace>
  </system.diagnostics>
</configuration>
```

#### Check IIS Logs

Default location: `C:\inetpub\logs\LogFiles\W3SVC1\`

```powershell
# View recent logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 50
```

### Backup and Recovery

#### Backup Database

```sql
-- SQL Server
BACKUP DATABASE ComplaintManagementDB
TO DISK = 'C:\Backups\ComplaintManagementDB.bak'
WITH FORMAT, COMPRESSION;
```

#### Backup IIS Configuration

```powershell
# Export site configuration
Backup-WebConfiguration -Name "ComplaintManagement_Backup"

# Export to file
Export-WebConfiguration -ConfigurationPath "MACHINE/WEBROOT/APPHOST" -FileName "C:\Backups\IIS_Config.xml"
```

### Load Balancing (Advanced)

For multiple IIS servers:

1. Use external load balancer (Azure Load Balancer, F5, etc.)
2. Share session state with SQL Server or Redis
3. Use shared file storage for uploaded documents
4. Centralized logging

### Health Checks

Create a health check endpoint:

```csharp
// Controllers/HealthController.cs
public class HealthController : Controller
{
    [AllowAnonymous]
    public ActionResult Index()
    {
        try
        {
            // Check database
            using (var db = new ApplicationDbContext())
            {
                db.Database.Connection.Open();
                db.Database.Connection.Close();
            }

            return Content("OK", "text/plain");
        }
        catch
        {
            Response.StatusCode = 503;
            return Content("UNHEALTHY", "text/plain");
        }
    }
}
```

Access: `http://your-server/Health`

### Production Checklist

- [ ] SSL/HTTPS enabled
- [ ] Debug mode disabled in Web.config
- [ ] CustomErrors set to "On"
- [ ] Strong passwords for database
- [ ] Regular database backups scheduled
- [ ] Log rotation configured
- [ ] Firewall rules configured
- [ ] Application pool runs under dedicated identity
- [ ] Connection strings secured (encrypted)
- [ ] Regular Windows updates applied
- [ ] Antivirus exclusions for IIS folders
- [ ] Monitoring/alerting configured

---

**Your application is now deployed and ready for production use!**

For support, refer to:
- IIS Documentation: docs.microsoft.com/iis
- ASP.NET Deployment: docs.microsoft.com/aspnet/web-forms/overview/deployment
