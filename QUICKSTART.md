# Quick Start Guide - Complaint Management System

## For Interview Candidates

### ⚡ 5-Minute Setup

#### Prerequisites
- **Container Runtime**: Docker Desktop OR Podman Desktop (the script auto-detects which one you have)
- **IDE**: Visual Studio 2019+ OR Visual Studio Code ([VS Code Setup Guide](VSCODE-SETUP.md))
- **.NET Framework 4.8**

#### 1. Start Database (30 seconds)
```powershell
.\start-database.ps1
```
- The script automatically detects Docker or Podman
- Pulls SQL Server 2022 image if needed
- Starts the container
- Wait for message: "SQL Server should be ready now"

**Works with both Docker and Podman - no configuration needed!**

#### 2. Open Solution (10 seconds)

**Visual Studio**:
- Double-click `ComplaintManagement.sln`
- Wait for Visual Studio to load

**VS Code**:
- Run: `code ComplaintManagement.code-workspace`
- Or: `code .`
- Install recommended extensions when prompted

#### 3. Run Application (20 seconds)

**Visual Studio**:
- Press `F5` in Visual Studio
- Browser opens automatically to `http://localhost:5000`

**VS Code**:
- Press `Ctrl+Shift+B` to build
- Run IIS Express: `& "C:\Program Files\IIS Express\iisexpress.exe" /path:$PWD\ComplaintManagement.Web /port:5000`
- Open browser to `http://localhost:5000`
- See [VSCODE-SETUP.md](VSCODE-SETUP.md) for detailed instructions

#### 4. Login (5 seconds)
Use any of these credentials:
- **Admin**: `admin` / `Admin@123`
- **Validator**: `validator1` / `Validator@123`
- **Legal**: `legal1` / `Legal@123`
- **Manager**: `legalmanager` / `Manager@123`

### 🎯 Key Areas to Demonstrate

#### 1. Workflow Process (5 minutes)
1. Login as **validator1** / `Validator@123`
2. See complaints in "Imported" status
3. Click "View Details" on a complaint
4. Click "Start Validation"
5. Click "Complete Validation" → Approve
6. Logout

#### 2. Legal Team (3 minutes)
1. Login as **legal1** / `Legal@123`
2. See complaint you just approved
3. Click "Start Legal Analysis"
4. Click "Complete Legal Analysis"
5. Add analysis notes → Submit
6. Logout

#### 3. Manager Approval (2 minutes)
1. Login as **legalmanager** / `Manager@123`
2. See complaint awaiting approval
3. Click "Review Complaint"
4. Approve or Reject → Submit
5. Logout

#### 4. Administrative Team (3 minutes)
1. Login as **admin1** / `Admin@123`
2. See approved complaint
3. Click "Start Administrative Review"
4. Click "Send Response"
5. Draft customer response → Send
6. Logout

#### 5. Admin Dashboard (3 minutes)
1. Login as **admin** / `Admin@123`
2. View dashboard with statistics
3. Click "All Complaints" - see all complaints
4. Click "Manage Users" - see user list
5. Click "Create New User" - show user creation
6. Click "Manage Teams" - see team structure

### 📊 Demo Flow Suggestions

#### Scenario 1: Complete Workflow (10 min)
Show a complaint moving through entire lifecycle from import to closure.

#### Scenario 2: Manager Rejection (5 min)
Demonstrate rejection by manager, complaint returning to legal team.

#### Scenario 3: Admin Functions (5 min)
- Create new user
- Assign to team
- View system statistics
- Review all complaints

### 🔑 Key Technical Points to Highlight

1. **Architecture**
   - Clean MVC separation
   - Service layer for business logic
   - ViewModels for data transfer
   - Entity Framework Code First

2. **Security**
   - Forms Authentication
   - Role-based authorization
   - Password hashing (SHA256)
   - CSRF protection with AntiForgeryToken

3. **Database**
   - SQL Server 2022 in Docker
   - Entity Framework 6
   - Automatic database creation
   - Seed data for demo

4. **Workflow**
   - State machine pattern
   - Audit trail with ComplaintHistory
   - Role-based action restrictions
   - Status progression enforcement

5. **UI/UX**
   - Bootstrap responsive design
   - Status badges with color coding
   - Workflow progress visualization
   - Form validation

### 🔧 Troubleshooting

#### Database not connecting?
Check if your container runtime is running:
```powershell
# For Docker
docker ps

# For Podman
podman ps
```
Should show `complaint-management-db` running.

If not, restart the database:
```powershell
.\stop-database.ps1
.\start-database.ps1
```

The script will show which runtime it detected (Docker or Podman).

#### Container runtime not found?
Install one of these:
- **Docker Desktop**: https://www.docker.com/products/docker-desktop
- **Podman Desktop**: https://podman-desktop.io/

The setup script works with both automatically!

#### Build errors?
In Visual Studio Package Manager Console:
```powershell
Update-Package -reinstall
```

#### Port 5000 in use?
Change port in Visual Studio:
- Project Properties → Web → Project Url

### 📝 Talking Points for Interview

1. **Why .NET 4.8?**
   - Still widely used in enterprise
   - IIS deployment
   - Windows-only environments
   - Legacy system compatibility

2. **Why No JavaScript Framework?**
   - Server-side rendering
   - Simpler deployment
   - Better SEO
   - Progressive enhancement
   - Meets requirement

3. **Database Design**
   - Normalized structure
   - Foreign key relationships
   - Audit trail pattern
   - Enum for status management

4. **Security Considerations**
   - Authentication vs Authorization
   - Password security
   - SQL injection prevention (EF parameterization)
   - XSS prevention (Razor encoding)

5. **Scalability**
   - Can add caching layer
   - Can implement job queues
   - Database can be clustered
   - Stateless design for load balancing

### 🎬 Interview Script

**Opening (2 min)**
"I'll demonstrate a complaint management system for a central bank. It manages the complete lifecycle of customer complaints against supervised banks through a multi-team workflow."

**Architecture Overview (3 min)**
"The application uses .NET 4.8 MVC with Entity Framework, SQL Server 2022 in Docker, and Bootstrap for UI. It follows clean architecture principles with separation of concerns."

**Live Demo (10-15 min)**
Walk through complete workflow as described above.

**Code Review (5-10 min)**
- Show Models and relationships
- Show Controllers and services
- Show workflow logic
- Show authentication/authorization

**Questions (remaining time)**
Answer technical questions about implementation.

### 📞 Common Interview Questions

**Q: Why Entity Framework instead of direct SQL?**
A: Faster development, type safety, automatic migrations, LINQ queries, prevents SQL injection.

**Q: How would you handle concurrent edits?**
A: Implement optimistic concurrency with row version/timestamp columns.

**Q: How would you scale this?**
A: Load balancer, database read replicas, Redis caching, async processing with message queues.

**Q: How would you test this?**
A: Unit tests for services, integration tests for controllers, UI tests with Selenium.

**Q: Security concerns?**
A: HTTPS, password hashing, parameterized queries, CSRF tokens, role-based access, audit logging.

### 🚀 Advanced Features to Mention

If asked about enhancements:
- Email notifications (SMTP integration)
- Document attachments (file upload)
- Advanced search/filtering
- Reports and analytics
- Export to Excel/PDF
- API for mobile apps
- Real-time updates (SignalR)
- Workflow customization
- SLA tracking

### 🎓 Learning Resources

If interested in extending:
- ASP.NET MVC docs: docs.microsoft.com/aspnet/mvc
- Entity Framework: docs.microsoft.com/ef
- Bootstrap: getbootstrap.com

---

**Good luck with your interview! 🎉**

Remember: Focus on understanding the workflow and being able to explain your architectural decisions.
