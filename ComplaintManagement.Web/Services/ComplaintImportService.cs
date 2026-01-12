using ComplaintManagement.Web.Data;
using ComplaintManagement.Web.Helpers;
using ComplaintManagement.Web.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace ComplaintManagement.Web.Services
{
    public class ComplaintImportService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _importApiUrl;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(ComplaintImportService));

        public ComplaintImportService(ApplicationDbContext context, string importApiUrl)
        {
            _context = context;
            _importApiUrl = importApiUrl;
        }

        public async Task<ImportResult> ImportComplaintsAsync()
        {
            var sw = Stopwatch.StartNew();
            var result = new ImportResult();

            log.Info($"Starting complaint import from: {_importApiUrl}");
            LogHelper.LogAudit("SYSTEM", "IMPORT_START", $"URL: {_importApiUrl}");

            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(5);
                    var response = await client.GetAsync(_importApiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var externalComplaints = JsonConvert.DeserializeObject<List<ExternalComplaint>>(json);

                        log.Info($"Received {externalComplaints.Count} complaints from external API");

                        foreach (var externalComplaint in externalComplaints)
                        {
                            try
                            {
                                // Check if complaint already exists
                                var exists = _context.Complaints.Any(c => c.ExternalReferenceId == externalComplaint.ReferenceId);
                                if (exists)
                                {
                                    log.Debug($"Skipping duplicate complaint: {externalComplaint.ReferenceId}");
                                    result.SkippedCount++;
                                    continue;
                                }

                                // Find or create supervised entity
                                var entity = _context.SupervisedEntities
                                    .FirstOrDefault(e => e.EntityCode == externalComplaint.EntityCode);

                                if (entity == null)
                                {
                                    entity = new SupervisedEntity
                                    {
                                        EntityName = externalComplaint.EntityName,
                                        EntityCode = externalComplaint.EntityCode,
                                        EntityType = "Bank",
                                        IsActive = true
                                    };
                                    _context.SupervisedEntities.Add(entity);
                                    _context.SaveChanges();
                                }

                                // Generate complaint number
                                var year = DateTime.Now.Year;
                                var lastNumber = _context.Complaints
                                    .Where(c => c.ComplaintNumber.StartsWith($"CMP-{year}"))
                                    .OrderByDescending(c => c.ComplaintNumber)
                                    .Select(c => c.ComplaintNumber)
                                    .FirstOrDefault();

                                int nextNumber = 1;
                                if (lastNumber != null)
                                {
                                    var parts = lastNumber.Split('-');
                                    if (parts.Length == 3 && int.TryParse(parts[2], out int num))
                                    {
                                        nextNumber = num + 1;
                                    }
                                }

                                var complaintNumber = $"CMP-{year}-{nextNumber:D4}";

                                // Create complaint
                                var complaint = new Complaint
                                {
                                    ComplaintNumber = complaintNumber,
                                    CustomerName = externalComplaint.CustomerName,
                                    CustomerIdDocument = externalComplaint.CustomerIdDocument,
                                    CustomerEmail = externalComplaint.CustomerEmail,
                                    CustomerPhone = externalComplaint.CustomerPhone,
                                    SupervisedEntityId = entity.SupervisedEntityId,
                                    Description = externalComplaint.Description,
                                    Category = externalComplaint.Category,
                                    Status = ComplaintStatus.Imported,
                                    ReceivedDate = externalComplaint.ReceivedDate,
                                    CreatedDate = DateTime.Now,
                                    ModifiedDate = DateTime.Now,
                                    ExternalReferenceId = externalComplaint.ReferenceId
                                };

                                _context.Complaints.Add(complaint);
                                _context.SaveChanges();

                                result.ImportedCount++;
                                log.Debug($"Successfully imported complaint: {externalComplaint.ReferenceId}");
                            }
                            catch (Exception ex)
                            {
                                result.ErrorCount++;
                                result.Errors.Add($"Error importing {externalComplaint.ReferenceId}: {ex.Message}");
                                log.Error($"Failed to import complaint {externalComplaint.ReferenceId}", ex);
                            }
                        }
                    }
                    else
                    {
                        result.ErrorCount++;
                        result.Errors.Add($"API returned status code: {response.StatusCode}");
                        log.Error($"External API returned unsuccessful status code: {response.StatusCode}");
                    }
                }

                sw.Stop();
                log.Info($"Import completed in {sw.ElapsedMilliseconds}ms - Imported: {result.ImportedCount}, Skipped: {result.SkippedCount}, Errors: {result.ErrorCount}");
                LogHelper.LogPerformance("ComplaintImport", sw.ElapsedMilliseconds,
                    $"Total: {result.ImportedCount + result.SkippedCount + result.ErrorCount}, Success: {result.ImportedCount}");
            }
            catch (Exception ex)
            {
                sw.Stop();
                result.ErrorCount++;
                result.Errors.Add($"Import failed: {ex.Message}");
                log.Error("Complaint import failed with exception", ex);
                LogHelper.LogPerformance("ComplaintImport", sw.ElapsedMilliseconds, $"FAILED: {ex.Message}");
            }

            return result;
        }
    }

    // DTO for external API
    public class ExternalComplaint
    {
        public string ReferenceId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerIdDocument { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string EntityCode { get; set; }
        public string EntityName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime ReceivedDate { get; set; }
    }

    public class ImportResult
    {
        public int ImportedCount { get; set; }
        public int SkippedCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
