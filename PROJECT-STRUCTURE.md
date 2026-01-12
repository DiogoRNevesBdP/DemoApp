# Project Structure Overview

## Complaint Management System - File Organization

### Root Directory
```
DemoApp/
├── ComplaintManagement.sln          # Visual Studio Solution
├── ComplaintManagement.Web/         # Main MVC Application
├── docker-compose.yml               # SQL Server container configuration
├── start-database.ps1               # Database startup script
├── stop-database.ps1                # Database shutdown script
├── README.md                        # Complete documentation
├── QUICKSTART.md                    # 5-minute setup guide
├── DEPLOYMENT.md                    # IIS deployment instructions
├── Database-Setup.sql               # Manual database setup reference
└── .gitignore                       # Git ignore rules
```

### Application Structure
```
ComplaintManagement.Web/
├── App_Start/                       # Application startup configuration
│   ├── BundleConfig.cs             # Script and CSS bundling
│   ├── FilterConfig.cs             # Global MVC filters
│   └── RouteConfig.cs              # URL routing rules
│
├── Controllers/                     # MVC Controllers
│   ├── AccountController.cs        # Authentication (login/logout)
│   ├── AdminController.cs          # Admin dashboard and user management
│   ├── ComplaintsController.cs     # Complaint workflow actions
│   └── HomeController.cs           # Landing page
│
├── Data/                           # Database layer
│   ├── ApplicationDbContext.cs     # Entity Framework context
│   └── DbInitializer.cs           # Database seeding
│
├── Models/                         # Domain models (entities)
│   ├── Complaint.cs               # Main complaint entity
│   ├── ComplaintHistory.cs        # Audit trail
│   ├── Enums.cs                   # Status and role enumerations
│   ├── SupervisedEntity.cs        # Banks/financial institutions
│   ├── Team.cs                    # Organizational teams
│   └── User.cs                    # System users
│
├── Services/                       # Business logic layer
│   ├── ComplaintImportService.cs  # External API integration
│   └── ComplaintWorkflowService.cs # Workflow state management
│
├── ViewModels/                     # Data transfer objects
│   ├── AccountViewModels.cs       # Login forms
│   ├── AdminViewModels.cs         # Admin screens
│   └── ComplaintViewModels.cs     # Complaint forms
│
├── Views/                          # Razor views
│   ├── Account/
│   │   └── Login.cshtml           # Login page
│   ├── Admin/
│   │   ├── Index.cshtml           # Dashboard
│   │   ├── AllComplaints.cshtml   # All complaints view
│   │   ├── ManageUsers.cshtml     # User list
│   │   ├── ManageTeams.cshtml     # Team list
│   │   ├── CreateUser.cshtml      # Create user form
│   │   └── EditUser.cshtml        # Edit user form
│   ├── Complaints/
│   │   ├── Index.cshtml           # My complaints list
│   │   ├── Details.cshtml         # Complaint details
│   │   ├── CompleteValidation.cshtml
│   │   ├── CompleteLegalAnalysis.cshtml
│   │   ├── ManagerReview.cshtml
│   │   └── SendResponse.cshtml
│   ├── Home/
│   │   └── Index.cshtml           # Landing page
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Master layout
│   │   └── Error.cshtml           # Error page
│   ├── _ViewStart.cshtml          # Layout specification
│   └── Web.config                 # Views configuration
│
├── Content/                        # Static CSS files
│   ├── bootstrap.css              # Bootstrap styles
│   └── Site.css                   # Custom styles
│
├── Scripts/                        # JavaScript libraries
│   ├── jquery-*.js                # jQuery library
│   ├── bootstrap.js               # Bootstrap scripts
│   └── jquery.validate*.js        # Client-side validation
│
├── Properties/
│   └── AssemblyInfo.cs            # Assembly metadata
│
├── Global.asax.cs                 # Application startup
├── Web.config                     # Application configuration
└── packages.config                # NuGet dependencies
```

## Key Files Explained

### Configuration Files

**Web.config**
- Database connection string
- Authentication settings (Forms Auth)
- External API URL
- System-level configuration

**packages.config**
- NuGet package dependencies
- Entity Framework 6.4.4
- ASP.NET MVC 5.2.9
- Bootstrap 5.3.0

**docker-compose.yml**
- SQL Server 2022 container
- Port 1433 exposed
- Volume for data persistence

### Core Business Logic

**ComplaintWorkflowService.cs**
- StartValidation() - Begin validation process
- CompleteValidation() - Finish validation (approve/reject)
- StartLegalAnalysis() - Begin legal review
- CompleteLegalAnalysis() - Finish legal review
- ManagerReview() - Manager approval/rejection
- StartAdministrativeReview() - Begin admin processing
- SendResponse() - Send customer response
- CloseComplaint() - Final closure

**ComplaintImportService.cs**
- ImportComplaintsAsync() - Fetch from external API
- Parse JSON and create complaints
- Check for duplicates
- Create supervised entities if needed

### Database Models

**Complaint** (Main entity)
- Customer information
- Supervised entity reference
- Status tracking
- Dates for each workflow stage
- Notes from each team

**ComplaintHistory** (Audit trail)
- Every status change
- User who performed action
- Timestamp
- Action description

**User** (Authentication & Authorization)
- Credentials (username, password hash)
- Role (determines access)
- Team assignment
- Active/inactive status

### Controllers

**AccountController**
- Login (GET/POST)
- Logout
- Forms authentication ticket creation
- Password hashing (SHA256)

**ComplaintsController**
- Index() - List complaints for user's team
- Details() - View complaint details
- StartValidation() - Begin validation
- CompleteValidation() - Finish validation
- StartLegalAnalysis() - Begin legal work
- CompleteLegalAnalysis() - Finish legal work
- ManagerReview() - Manager decision
- StartAdministrativeReview() - Begin admin work
- SendResponse() - Send customer response

**AdminController**
- Index() - Dashboard with statistics
- AllComplaints() - View all complaints
- ManageUsers() - List all users
- CreateUser() - Add new user
- EditUser() - Modify existing user
- ManageTeams() - View teams

### Views

**Layout Pattern**
- _ViewStart.cshtml → Sets default layout
- _Layout.cshtml → Master page with nav bar
- Individual views → Inherit from layout

**Key Views**
- Login.cshtml - Beautiful gradient login page
- Index.cshtml (Complaints) - Table of complaints for team
- Details.cshtml - Complete complaint information + workflow
- Admin/Index.cshtml - Dashboard with statistics

## Database Schema

### Relationships
```
Teams (1) ──< (M) Users
Users (1) ──< (M) ComplaintHistory
SupervisedEntities (1) ──< (M) Complaints
Complaints (1) ──< (M) ComplaintHistory
```

### Enumerations

**ComplaintStatus**
1. Imported
2. UnderValidation
3. UnderLegalAnalysis
4. AwaitingManagerApproval
5. ManagerApproved
6. ManagerRejected
7. UnderAdministrativeReview
8. ResponseSent
9. Closed

**UserRole**
1. Admin
2. ValidationTeamMember
3. LegalTeamMember
4. LegalManager
5. AdministrativeTeamMember

**TeamType**
1. ValidationTeam
2. LegalTeam
3. AdministrativeTeam

## Workflow State Machine

```
[Imported]
    ↓ (Validation Team: Start Validation)
[UnderValidation]
    ↓ (Validation Team: Complete - Approve)
    ↓ (Validation Team: Complete - Reject) → [Closed]
[UnderLegalAnalysis]
    ↓ (Legal Team: Complete Analysis)
[AwaitingManagerApproval]
    ↓ (Manager: Approve)
    ↓ (Manager: Reject) → [UnderLegalAnalysis]
[ManagerApproved]
    ↓ (Auto-transition)
[UnderAdministrativeReview]
    ↓ (Admin Team: Send Response)
[ResponseSent]
    ↓ (Optional: Close)
[Closed]
```

## Security Features

1. **Authentication**
   - Forms Authentication
   - Session-based (8 hours)
   - Remember me option
   - Secure cookies (HttpOnly)

2. **Authorization**
   - Role-based access control
   - Action-level authorization
   - View-level access restrictions
   - Team-based complaint filtering

3. **Password Security**
   - SHA256 hashing
   - No plain text storage
   - Minimum 6 characters (configurable)

4. **Anti-CSRF**
   - @Html.AntiForgeryToken() in all forms
   - [ValidateAntiForgeryToken] on POST actions

5. **SQL Injection Prevention**
   - Entity Framework parameterization
   - No raw SQL queries

6. **XSS Prevention**
   - Razor automatic encoding
   - @Html helpers

## Extensibility Points

### Adding New Roles
1. Add to `UserRole` enum in Enums.cs
2. Update authorization logic in controllers
3. Create specific views if needed
4. Update navigation in _Layout.cshtml

### Adding New Workflow Steps
1. Add status to `ComplaintStatus` enum
2. Update `ComplaintWorkflowService` with new methods
3. Add action methods in `ComplaintsController`
4. Create corresponding views
5. Update Details view to show new step

### Adding Email Notifications
1. Add SMTP settings to Web.config
2. Create EmailService class
3. Call from ComplaintWorkflowService methods
4. Send emails on status changes

### Adding File Attachments
1. Add Documents table and model
2. Add file upload fields to views
3. Store files in App_Data or Azure Blob Storage
4. Display in complaint details

### Adding Reports
1. Create ReportsController
2. Add report generation logic (PDF, Excel)
3. Use libraries like iTextSharp or EPPlus
4. Create report views

## Performance Considerations

### Current Implementation
- Synchronous operations
- No caching
- Direct database queries
- Stateless design (good for scaling)

### Potential Optimizations
1. **Caching**
   - Output caching for static pages
   - Redis for session state
   - Memory cache for lookup data

2. **Async Operations**
   - Convert to async/await pattern
   - Background jobs for imports

3. **Database**
   - Add indexes on foreign keys
   - Implement pagination
   - Use stored procedures for complex queries

4. **CDN**
   - Serve static files from CDN
   - Reduce server load

## Testing Strategy

### Unit Tests (Recommended)
- Service layer methods
- Workflow state transitions
- Business logic validation

### Integration Tests
- Controller actions
- Database operations
- Authentication flow

### UI Tests
- Selenium for end-to-end testing
- Login flow
- Complete workflow scenarios

## Monitoring and Logging

### Current Implementation
- IIS logs (access logs)
- Windows Event Log (errors)
- SQL Server logs

### Recommended Additions
- Application Insights
- ELK Stack (Elasticsearch, Logstash, Kibana)
- Custom logging with log4net or NLog
- Health check endpoints
- Performance counters

## Maintenance Tasks

### Regular Tasks
1. Database backups (daily)
2. Log rotation (weekly)
3. Security updates (monthly)
4. Performance monitoring (continuous)

### Cleanup Tasks
1. Archive old complaints (yearly)
2. Remove inactive users (as needed)
3. Optimize database indexes (quarterly)

## Documentation Links

- [README.md](README.md) - Complete setup and features
- [QUICKSTART.md](QUICKSTART.md) - 5-minute setup guide
- [DEPLOYMENT.md](DEPLOYMENT.md) - IIS deployment
- [Database-Setup.sql](Database-Setup.sql) - Database reference

## Support Contacts

For interview purposes, this is a demonstration application.
In production, maintain a support contacts section with:
- Development team contacts
- Database administrator
- System administrator
- Help desk information

---

**Last Updated**: January 2026
**Version**: 1.0.0
