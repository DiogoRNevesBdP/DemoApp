using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.Models;
using ComplaintManagement.Web.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ComplaintManagement.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(HomeController));
        private readonly ApplicationDbContext _context;

        public HomeController()
        {
            _context = new ApplicationDbContext();
        }

        public ActionResult Index()
        {
            var userRole = GetCurrentUserRole();
            log.Info($"Home page accessed, redirecting based on role: {userRole}");

            // Redirect based on role
            switch (userRole)
            {
                case UserRole.Admin:
                    return RedirectToAction("Index", "Admin");
                case UserRole.ValidationTeamMember:
                case UserRole.LegalTeamMember:
                case UserRole.LegalManager:
                case UserRole.AdministrativeTeamMember:
                    return RedirectToAction("Index", "Complaints");
                default:
                    log.Warn($"Unknown user role attempted access: {userRole}");
                    return RedirectToAction("Login", "Account");
            }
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
            return UserRole.ValidationTeamMember; // Default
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
