using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.Models;
using ComplaintManagement.Web.ViewModels;
using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

namespace ComplaintManagement.Web.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(AdminController));
        private readonly ApplicationDbContext _context;

        public AdminController()
        {
            _context = new ApplicationDbContext();
        }

        // GET: Admin
        public ActionResult Index()
        {
            var userRole = GetCurrentUserRole();
            log.Info($"Admin dashboard accessed by User ID: {GetCurrentUserId()}, Role: {userRole}");

            if (userRole != UserRole.Admin)
            {
                log.Warn($"Unauthorized access attempt to Admin dashboard by User ID: {GetCurrentUserId()}");
                return new HttpUnauthorizedResult();
            }

            var viewModel = new DashboardViewModel
            {
                TotalComplaints = _context.Complaints.Count(),
                ImportedComplaints = _context.Complaints.Count(c => c.Status == ComplaintStatus.Imported),
                UnderValidation = _context.Complaints.Count(c => c.Status == ComplaintStatus.UnderValidation),
                UnderLegalAnalysis = _context.Complaints.Count(c => c.Status == ComplaintStatus.UnderLegalAnalysis),
                AwaitingManagerApproval = _context.Complaints.Count(c => c.Status == ComplaintStatus.AwaitingManagerApproval),
                UnderAdministrativeReview = _context.Complaints.Count(c => c.Status == ComplaintStatus.UnderAdministrativeReview),
                ClosedComplaints = _context.Complaints.Count(c => c.Status == ComplaintStatus.Closed),
                TotalUsers = _context.Users.Count(u => u.IsActive),
                TotalTeams = _context.Teams.Count(t => t.IsActive),
                TotalSupervisedEntities = _context.SupervisedEntities.Count(e => e.IsActive),
                RecentComplaints = _context.Complaints
                    .Include(c => c.SupervisedEntity)
                    .OrderByDescending(c => c.CreatedDate)
                    .Take(10)
                    .Select(c => new ComplaintListViewModel
                    {
                        ComplaintId = c.ComplaintId,
                        ComplaintNumber = c.ComplaintNumber,
                        CustomerName = c.CustomerName,
                        SupervisedEntityName = c.SupervisedEntity.EntityName,
                        Category = c.Category,
                        Status = c.Status,
                        ReceivedDate = c.ReceivedDate
                    }).ToList()
            };

            return View(viewModel);
        }

        // GET: Admin/AllComplaints
        public ActionResult AllComplaints()
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            var complaints = _context.Complaints
                .Include(c => c.SupervisedEntity)
                .OrderByDescending(c => c.ReceivedDate)
                .Select(c => new ComplaintListViewModel
                {
                    ComplaintId = c.ComplaintId,
                    ComplaintNumber = c.ComplaintNumber,
                    CustomerName = c.CustomerName,
                    SupervisedEntityName = c.SupervisedEntity.EntityName,
                    Category = c.Category,
                    Status = c.Status,
                    ReceivedDate = c.ReceivedDate
                }).ToList();

            return View(complaints);
        }

        // GET: Admin/ManageUsers
        public ActionResult ManageUsers()
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            var users = _context.Users
                .Include(u => u.Team)
                .OrderBy(u => u.FullName)
                .Select(u => new UserListViewModel
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    TeamName = u.Team.TeamName,
                    IsActive = u.IsActive
                }).ToList();

            return View(users);
        }

        // GET: Admin/CreateUser
        public ActionResult CreateUser()
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            ViewBag.Teams = new SelectList(_context.Teams.Where(t => t.IsActive), "TeamId", "TeamName");
            return View(new CreateUserViewModel());
        }

        // POST: Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateUser(CreateUserViewModel model)
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            if (ModelState.IsValid)
            {
                // Check if username exists
                if (_context.Users.Any(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    ViewBag.Teams = new SelectList(_context.Teams.Where(t => t.IsActive), "TeamId", "TeamName");
                    return View(model);
                }

                var user = new User
                {
                    Username = model.Username,
                    FullName = model.FullName,
                    Email = model.Email,
                    PasswordHash = HashPassword(model.Password),
                    Role = model.Role,
                    TeamId = model.TeamId,
                    IsActive = model.IsActive,
                    CreatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                TempData["Success"] = "User created successfully.";
                return RedirectToAction("ManageUsers");
            }

            ViewBag.Teams = new SelectList(_context.Teams.Where(t => t.IsActive), "TeamId", "TeamName");
            return View(model);
        }

        // GET: Admin/EditUser/5
        public ActionResult EditUser(int id)
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var viewModel = new EditUserViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                TeamId = user.TeamId,
                IsActive = user.IsActive
            };

            ViewBag.Teams = new SelectList(_context.Teams.Where(t => t.IsActive), "TeamId", "TeamName", user.TeamId);
            return View(viewModel);
        }

        // POST: Admin/EditUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUser(EditUserViewModel model)
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            if (ModelState.IsValid)
            {
                var user = _context.Users.Find(model.UserId);
                if (user == null)
                {
                    return HttpNotFound();
                }

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.Role = model.Role;
                user.TeamId = model.TeamId;
                user.IsActive = model.IsActive;

                _context.SaveChanges();

                TempData["Success"] = "User updated successfully.";
                return RedirectToAction("ManageUsers");
            }

            ViewBag.Teams = new SelectList(_context.Teams.Where(t => t.IsActive), "TeamId", "TeamName", model.TeamId);
            return View(model);
        }

        // GET: Admin/ManageTeams
        public ActionResult ManageTeams()
        {
            var userRole = GetCurrentUserRole();
            if (userRole != UserRole.Admin)
            {
                return new HttpUnauthorizedResult();
            }

            var teams = _context.Teams
                .Select(t => new TeamListViewModel
                {
                    TeamId = t.TeamId,
                    TeamName = t.TeamName,
                    TeamType = t.TeamType,
                    Description = t.Description,
                    MemberCount = t.Members.Count(m => m.IsActive),
                    IsActive = t.IsActive
                }).ToList();

            return View(teams);
        }

        private UserRole GetCurrentUserRole()
        {
            if (User.Identity.IsAuthenticated)
            {
                var identity = User.Identity as System.Web.Security.FormsIdentity;
                if (identity != null)
                {
                    var ticket = identity.Ticket;
                    var userData = ticket.UserData.Split('|');
                    if (userData.Length >= 2 && Enum.TryParse<UserRole>(userData[1], out var role))
                    {
                        return role;
                    }
                }
            }
            return UserRole.ValidationTeamMember;
        }

        private int GetCurrentUserId()
        {
            if (User.Identity.IsAuthenticated)
            {
                var identity = User.Identity as System.Web.Security.FormsIdentity;
                if (identity != null)
                {
                    var ticket = identity.Ticket;
                    var userData = ticket.UserData.Split('|');
                    if (userData.Length >= 1 && int.TryParse(userData[0], out var userId))
                    {
                        return userId;
                    }
                }
            }
            return 0;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
