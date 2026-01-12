using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.ViewModels;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace ComplaintManagement.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(AccountController));

        public AccountController()
        {
            _context = new ApplicationDbContext();
        }

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            log.Debug($"Login page accessed. ReturnUrl: {returnUrl}");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                log.Warn($"Login attempt with invalid model state for username: {model?.Username}");
                return View(model);
            }

            var passwordHash = HashPassword(model.Password);
            var user = _context.Users.FirstOrDefault(u =>
                u.Username == model.Username &&
                u.PasswordHash == passwordHash &&
                u.IsActive);

            if (user != null)
            {
                log.Info($"Successful login for user: {user.Username} (ID: {user.UserId}, Role: {user.Role})");
                LogHelper.LogAudit(user.Username, "LOGIN", $"User logged in successfully. Role: {user.Role}");

                // Create authentication ticket
                var ticket = new FormsAuthenticationTicket(
                    1,
                    user.Username,
                    DateTime.Now,
                    DateTime.Now.AddHours(8),
                    model.RememberMe,
                    $"{user.UserId}|{user.Role}|{user.FullName}",
                    FormsAuthentication.FormsCookiePath);

                var encryptedTicket = FormsAuthentication.Encrypt(ticket);
                var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                {
                    HttpOnly = true,
                    Secure = FormsAuthentication.RequireSSL,
                    Path = FormsAuthentication.FormsCookiePath
                };

                if (ticket.IsPersistent)
                {
                    cookie.Expires = ticket.Expiration;
                }

                Response.Cookies.Add(cookie);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            log.Warn($"Failed login attempt for username: {model.Username}");
            LogHelper.LogAudit(model.Username ?? "UNKNOWN", "LOGIN_FAILED", "Invalid username or password");
            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            var username = User.Identity.Name;
            log.Info($"User logout: {username}");
            LogHelper.LogAudit(username, "LOGOUT", "User logged out");

            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login", "Account");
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
