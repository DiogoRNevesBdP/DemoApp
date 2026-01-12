using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.Models;
using System;
using System.Diagnostics;
using System.Linq;

namespace ComplaintManagement.Web.Services
{
    public class ComplaintWorkflowService
    {
        private readonly ApplicationDbContext _context;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(ComplaintWorkflowService));

        public ComplaintWorkflowService(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool StartValidation(int complaintId, int userId)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                log.Info($"Starting validation for Complaint ID: {complaintId}, User ID: {userId}");

                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"StartValidation failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.Imported)
                {
                    log.Warn($"StartValidation failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status, expected Imported");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.Status = ComplaintStatus.UnderValidation;
                complaint.ValidationStartDate = DateTime.Now;
                complaint.ValidationUserId = userId;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, oldStatus, complaint.Status, "Started validation");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "START_VALIDATION",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("StartValidation", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Validation started successfully for Complaint {complaint.ComplaintNumber}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error starting validation for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool CompleteValidation(int complaintId, int userId, string notes, bool approved)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                log.Info($"Completing validation for Complaint ID: {complaintId}, User ID: {userId}, Approved: {approved}");

                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"CompleteValidation failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.UnderValidation)
                {
                    log.Warn($"CompleteValidation failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.ValidationCompletedDate = DateTime.Now;
                complaint.ValidationNotes = notes;
                complaint.ModifiedDate = DateTime.Now;

                if (approved)
                {
                    complaint.Status = ComplaintStatus.UnderLegalAnalysis;
                    AddHistory(complaintId, userId, oldStatus, complaint.Status, "Validation completed - Approved");
                    log.Info($"Complaint {complaint.ComplaintNumber} approved - moving to Legal Analysis");
                }
                else
                {
                    complaint.Status = ComplaintStatus.Closed;
                    AddHistory(complaintId, userId, oldStatus, complaint.Status, "Validation completed - Rejected");
                    log.Info($"Complaint {complaint.ComplaintNumber} rejected - closing complaint");
                }

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "COMPLETE_VALIDATION",
                    $"Complaint: {complaint.ComplaintNumber}, Decision: {(approved ? "APPROVED" : "REJECTED")}");

                sw.Stop();
                LogHelper.LogPerformance("CompleteValidation", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error completing validation for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool StartLegalAnalysis(int complaintId, int userId)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Starting legal analysis for Complaint ID: {complaintId} by User ID: {userId}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"StartLegalAnalysis failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.UnderLegalAnalysis)
                {
                    log.Warn($"StartLegalAnalysis failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                complaint.LegalAnalysisStartDate = DateTime.Now;
                complaint.LegalAnalystUserId = userId;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, complaint.Status, complaint.Status, "Started legal analysis");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "START_LEGAL_ANALYSIS",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("StartLegalAnalysis", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Legal analysis started for Complaint {complaint.ComplaintNumber}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error starting legal analysis for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool CompleteLegalAnalysis(int complaintId, int userId, string notes)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Completing legal analysis for Complaint ID: {complaintId} by User ID: {userId}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"CompleteLegalAnalysis failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.UnderLegalAnalysis)
                {
                    log.Warn($"CompleteLegalAnalysis failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.Status = ComplaintStatus.AwaitingManagerApproval;
                complaint.LegalAnalysisCompletedDate = DateTime.Now;
                complaint.LegalAnalysisNotes = notes;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, oldStatus, complaint.Status, "Legal analysis completed");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "COMPLETE_LEGAL_ANALYSIS",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("CompleteLegalAnalysis", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Legal analysis completed for Complaint {complaint.ComplaintNumber} - moving to Manager Approval");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error completing legal analysis for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool ManagerReview(int complaintId, int managerId, bool approved, string notes)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Manager review for Complaint ID: {complaintId} by Manager ID: {managerId}, Decision: {(approved ? "APPROVED" : "REJECTED")}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"ManagerReview failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.AwaitingManagerApproval)
                {
                    log.Warn($"ManagerReview failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.ManagerReviewDate = DateTime.Now;
                complaint.ManagerUserId = managerId;
                complaint.ManagerApproved = approved;
                complaint.ManagerNotes = notes;
                complaint.ModifiedDate = DateTime.Now;

                if (approved)
                {
                    complaint.Status = ComplaintStatus.ManagerApproved;
                    AddHistory(complaintId, managerId, oldStatus, complaint.Status, "Manager approved");

                    // Move to administrative review
                    complaint.Status = ComplaintStatus.UnderAdministrativeReview;
                    AddHistory(complaintId, managerId, ComplaintStatus.ManagerApproved, complaint.Status, "Sent to administrative team");
                    log.Info($"Complaint {complaint.ComplaintNumber} approved by Manager - moving to Administrative Review");
                }
                else
                {
                    complaint.Status = ComplaintStatus.ManagerRejected;
                    AddHistory(complaintId, managerId, oldStatus, complaint.Status, "Manager rejected");

                    // Send back to legal team
                    complaint.Status = ComplaintStatus.UnderLegalAnalysis;
                    complaint.LegalAnalysisStartDate = null;
                    complaint.LegalAnalysisCompletedDate = null;
                    AddHistory(complaintId, managerId, ComplaintStatus.ManagerRejected, complaint.Status, "Sent back to legal team");
                    log.Info($"Complaint {complaint.ComplaintNumber} rejected by Manager - returning to Legal Analysis");
                }

                _context.SaveChanges();

                var manager = _context.Users.Find(managerId);
                LogHelper.LogAudit(manager?.Username ?? $"User_{managerId}", "MANAGER_REVIEW",
                    $"Complaint: {complaint.ComplaintNumber}, Decision: {(approved ? "APPROVED" : "REJECTED")}");

                sw.Stop();
                LogHelper.LogPerformance("ManagerReview", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error in manager review for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool StartAdministrativeReview(int complaintId, int userId)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Starting administrative review for Complaint ID: {complaintId} by User ID: {userId}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"StartAdministrativeReview failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.UnderAdministrativeReview)
                {
                    log.Warn($"StartAdministrativeReview failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                complaint.AdministrativeReviewStartDate = DateTime.Now;
                complaint.AdministrativeUserId = userId;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, complaint.Status, complaint.Status, "Started administrative review");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "START_ADMINISTRATIVE_REVIEW",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("StartAdministrativeReview", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Administrative review started for Complaint {complaint.ComplaintNumber}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error starting administrative review for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool SendResponse(int complaintId, int userId, string responseText)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Sending response for Complaint ID: {complaintId} by User ID: {userId}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"SendResponse failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.UnderAdministrativeReview)
                {
                    log.Warn($"SendResponse failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.Status = ComplaintStatus.ResponseSent;
                complaint.ResponseToCustomer = responseText;
                complaint.ResponseSentDate = DateTime.Now;
                complaint.AdministrativeCompletedDate = DateTime.Now;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, oldStatus, complaint.Status, "Response sent to customer");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "SEND_RESPONSE",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("SendResponse", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Response sent for Complaint {complaint.ComplaintNumber}");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error sending response for Complaint ID {complaintId}", ex);
                throw;
            }
        }

        public bool CloseComplaint(int complaintId, int userId)
        {
            var sw = Stopwatch.StartNew();
            log.Info($"Closing Complaint ID: {complaintId} by User ID: {userId}");

            try
            {
                var complaint = _context.Complaints.Find(complaintId);
                if (complaint == null)
                {
                    log.Warn($"CloseComplaint failed: Complaint ID {complaintId} not found");
                    return false;
                }

                if (complaint.Status != ComplaintStatus.ResponseSent)
                {
                    log.Warn($"CloseComplaint failed: Complaint {complaint.ComplaintNumber} is in {complaint.Status} status");
                    return false;
                }

                var oldStatus = complaint.Status;
                complaint.Status = ComplaintStatus.Closed;
                complaint.ModifiedDate = DateTime.Now;

                AddHistory(complaintId, userId, oldStatus, complaint.Status, "Complaint closed");

                _context.SaveChanges();

                var user = _context.Users.Find(userId);
                LogHelper.LogAudit(user?.Username ?? $"User_{userId}", "CLOSE_COMPLAINT",
                    $"Complaint: {complaint.ComplaintNumber}");

                sw.Stop();
                LogHelper.LogPerformance("CloseComplaint", sw.ElapsedMilliseconds, $"ComplaintId: {complaintId}");
                log.Info($"Complaint {complaint.ComplaintNumber} closed successfully");

                return true;
            }
            catch (Exception ex)
            {
                sw.Stop();
                log.Error($"Error closing Complaint ID {complaintId}", ex);
                throw;
            }
        }

        private void AddHistory(int complaintId, int userId, ComplaintStatus oldStatus, ComplaintStatus newStatus, string action)
        {
            var history = new ComplaintHistory
            {
                ComplaintId = complaintId,
                UserId = userId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                Action = action,
                ActionDate = DateTime.Now
            };

            _context.ComplaintHistories.Add(history);
        }
    }
}
