using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.Models;
using ComplaintManagement.Web.Services;
using ComplaintManagement.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ComplaintManagement.Web.Controllers
{
    [Authorize]
    public class ComplaintsController : Controller
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(ComplaintsController));
        private readonly ApplicationDbContext _context;
        private readonly ComplaintWorkflowService _workflowService;

        public ComplaintsController()
        {
            _context = new ApplicationDbContext();
            _workflowService = new ComplaintWorkflowService(_context);
        }

        // GET: Complaints
        public ActionResult Index()
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();
            log.Info($"Complaints Index accessed by User ID: {userId}, Role: {userRole}");

            var complaints = GetComplaintsForUser(userRole).ToList(); // Execute query first

            var viewModel = new List<ComplaintListViewModel>();
            foreach (var c in complaints)
            {
                viewModel.Add(new ComplaintListViewModel
                {
                    ComplaintId = c.ComplaintId,
                    ComplaintNumber = c.ComplaintNumber,
                    CustomerName = c.CustomerName,
                    SupervisedEntityName = c.SupervisedEntity.EntityName,
                    Category = c.Category,
                    Status = c.Status,
                    ReceivedDate = c.ReceivedDate,
                    AssignedToUser = GetAssignedUserName(c, userRole)
                });
            }

            ViewBag.UserRole = userRole;
            log.Debug($"Returning {viewModel.Count} complaints for user role: {userRole}");
            return View(viewModel);
        }

        // GET: Complaints/Details/5
        public ActionResult Details(int id)
        {
            log.Info($"Complaint details requested for ID: {id} by User ID: {GetCurrentUserId()}");

            var complaint = _context.Complaints
                .Include(c => c.SupervisedEntity)
                .Include(c => c.History.Select(h => h.User))
                .FirstOrDefault(c => c.ComplaintId == id);

            var viewModel = new ComplaintDetailsViewModel
            {
                ComplaintId = complaint.ComplaintId,
                ComplaintNumber = complaint.ComplaintNumber,
                CustomerName = complaint.CustomerName,
                CustomerIdDocument = complaint.CustomerIdDocument,
                CustomerEmail = complaint.CustomerEmail,
                CustomerPhone = complaint.CustomerPhone,
                SupervisedEntityName = complaint.SupervisedEntity.EntityName,
                Description = complaint.Description,
                Category = complaint.Category,
                Status = complaint.Status,
                ReceivedDate = complaint.ReceivedDate,
                ValidationStartDate = complaint.ValidationStartDate,
                ValidationCompletedDate = complaint.ValidationCompletedDate,
                ValidationUserName = GetUserNameById(complaint.ValidationUserId),
                ValidationNotes = complaint.ValidationNotes,
                LegalAnalysisStartDate = complaint.LegalAnalysisStartDate,
                LegalAnalysisCompletedDate = complaint.LegalAnalysisCompletedDate,
                LegalAnalystUserName = GetUserNameById(complaint.LegalAnalystUserId),
                LegalAnalysisNotes = complaint.LegalAnalysisNotes,
                ManagerReviewDate = complaint.ManagerReviewDate,
                ManagerUserName = GetUserNameById(complaint.ManagerUserId),
                ManagerApproved = complaint.ManagerApproved,
                ManagerNotes = complaint.ManagerNotes,
                AdministrativeReviewStartDate = complaint.AdministrativeReviewStartDate,
                AdministrativeCompletedDate = complaint.AdministrativeCompletedDate,
                AdministrativeUserName = GetUserNameById(complaint.AdministrativeUserId),
                ResponseToCustomer = complaint.ResponseToCustomer,
                ResponseSentDate = complaint.ResponseSentDate,
                History = complaint.History.OrderByDescending(h => h.ActionDate).Select(h => new ComplaintHistoryViewModel
                {
                    UserName = h.User.FullName,
                    Action = h.Action,
                    Notes = h.Notes,
                    ActionDate = h.ActionDate,
                    OldStatus = h.OldStatus,
                    NewStatus = h.NewStatus
                }).ToList()
            };

            ViewBag.UserRole = GetCurrentUserRole();
            return View(viewModel);
        }

        // POST: Complaints/StartValidation/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StartValidation(int id)
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.ValidationTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.StartValidation(id, userId);
            if (success)
            {
                TempData["Success"] = "Validation started successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to start validation. Please check the complaint status.";
            }

            return RedirectToAction("Details", new { id });
        }

        // GET: Complaints/CompleteValidation/5
        public ActionResult CompleteValidation(int id)
        {
            var complaint = _context.Complaints.Find(id);
            if (complaint == null || complaint.Status != ComplaintStatus.UnderValidation)
            {
                return HttpNotFound();
            }

            var viewModel = new CompleteValidationViewModel
            {
                ComplaintId = id
            };

            return View(viewModel);
        }

        // POST: Complaints/CompleteValidation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompleteValidation(CompleteValidationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.ValidationTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.CompleteValidation(model.ComplaintId, userId, model.Notes, model.Approved);
            if (success)
            {
                TempData["Success"] = "Validation completed successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Unable to complete validation.");
            return View(model);
        }

        // POST: Complaints/StartLegalAnalysis/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StartLegalAnalysis(int id)
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.LegalTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.StartLegalAnalysis(id, userId);
            if (success)
            {
                TempData["Success"] = "Legal analysis started successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to start legal analysis. Please check the complaint status.";
            }

            return RedirectToAction("Details", new { id });
        }

        // GET: Complaints/CompleteLegalAnalysis/5
        public ActionResult CompleteLegalAnalysis(int id)
        {
            var complaint = _context.Complaints.Find(id);
            if (complaint == null || complaint.Status != ComplaintStatus.UnderLegalAnalysis)
            {
                return HttpNotFound();
            }

            var viewModel = new CompleteLegalAnalysisViewModel
            {
                ComplaintId = id
            };

            return View(viewModel);
        }

        // POST: Complaints/CompleteLegalAnalysis
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompleteLegalAnalysis(CompleteLegalAnalysisViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.LegalTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.CompleteLegalAnalysis(model.ComplaintId, userId, model.Notes);
            if (success)
            {
                TempData["Success"] = "Legal analysis completed successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Unable to complete legal analysis.");
            return View(model);
        }

        // GET: Complaints/ManagerReview/5
        public ActionResult ManagerReview(int id)
        {
            var complaint = _context.Complaints.Find(id);
            if (complaint == null || complaint.Status != ComplaintStatus.AwaitingManagerApproval)
            {
                return HttpNotFound();
            }

            var viewModel = new ManagerReviewViewModel
            {
                ComplaintId = id
            };

            return View(viewModel);
        }

        // POST: Complaints/ManagerReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManagerReview(ManagerReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.LegalManager)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.ManagerReview(model.ComplaintId, userId, model.Approved, model.Notes);
            if (success)
            {
                TempData["Success"] = "Manager review completed successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Unable to complete manager review.");
            return View(model);
        }

        // POST: Complaints/StartAdministrativeReview/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StartAdministrativeReview(int id)
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.AdministrativeTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.StartAdministrativeReview(id, userId);
            if (success)
            {
                TempData["Success"] = "Administrative review started successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to start administrative review. Please check the complaint status.";
            }

            return RedirectToAction("Details", new { id });
        }

        // GET: Complaints/SendResponse/5
        public ActionResult SendResponse(int id)
        {
            var complaint = _context.Complaints.Find(id);
            if (complaint == null || complaint.Status != ComplaintStatus.UnderAdministrativeReview)
            {
                return HttpNotFound();
            }

            var viewModel = new SendResponseViewModel
            {
                ComplaintId = id
            };

            return View(viewModel);
        }

        // POST: Complaints/SendResponse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendResponse(SendResponseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            if (userRole != UserRole.AdministrativeTeamMember)
            {
                return new HttpUnauthorizedResult();
            }

            var success = _workflowService.SendResponse(model.ComplaintId, userId, model.ResponseText);
            if (success)
            {
                TempData["Success"] = "Response sent successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Unable to send response.");
            return View(model);
        }

        private IQueryable<Complaint> GetComplaintsForUser(UserRole role)
        {
            var baseQuery = _context.Complaints.Include(c => c.SupervisedEntity);

            switch (role)
            {
                case UserRole.ValidationTeamMember:
                    return baseQuery.Where(c => c.Status == ComplaintStatus.Imported ||
                                               c.Status == ComplaintStatus.UnderValidation);
                case UserRole.LegalTeamMember:
                    return baseQuery.Where(c => c.Status == ComplaintStatus.UnderLegalAnalysis);
                case UserRole.LegalManager:
                    return baseQuery.Where(c => c.Status == ComplaintStatus.AwaitingManagerApproval ||
                                               c.Status == ComplaintStatus.UnderLegalAnalysis);
                case UserRole.AdministrativeTeamMember:
                    return baseQuery.Where(c => c.Status == ComplaintStatus.UnderAdministrativeReview ||
                                               c.Status == ComplaintStatus.ResponseSent);
                default:
                    return baseQuery.Where(c => false); // No complaints
            }
        }

        private string GetAssignedUserName(Complaint complaint, UserRole role)
        {
            switch (role)
            {
                case UserRole.ValidationTeamMember:
                    return GetUserNameById(complaint.ValidationUserId);
                case UserRole.LegalTeamMember:
                case UserRole.LegalManager:
                    return GetUserNameById(complaint.LegalAnalystUserId);
                case UserRole.AdministrativeTeamMember:
                    return GetUserNameById(complaint.AdministrativeUserId);
                default:
                    return "Unassigned";
            }
        }

        private string GetUserNameById(int? userId)
        {
            if (userId == null) return "Unassigned";
            var user = _context.Users.Find(userId);
            return user?.FullName ?? "Unknown";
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
