using Bogus;
using ComplaintManagement.Web.Models;
using System;
using System.Linq;

namespace ComplaintManagement.Web.Data
{
    public static class ComplaintSeeder
    {
        public static void SeedComplaints(ApplicationDbContext context, int targetCount = 2000)
        {
            // Check if we already have enough complaints
            var currentCount = context.Complaints.Count();
            if (currentCount >= targetCount)
            {
                return; // Already seeded
            }

            // Get existing data
            var entities = context.SupervisedEntities.ToList();
            var users = context.Users.ToList();

            if (!entities.Any() || !users.Any())
            {
                throw new InvalidOperationException("Database must be initialized with entities and users before seeding complaints.");
            }

            // Get users by role
            var validators = users.Where(u => u.Role == UserRole.ValidationTeamMember).ToList();
            var legalAnalysts = users.Where(u => u.Role == UserRole.LegalTeamMember).ToList();
            var legalManagers = users.Where(u => u.Role == UserRole.LegalManager).ToList();
            var adminUsers = users.Where(u => u.Role == UserRole.AdministrativeTeamMember).ToList();

            // Setup Bogus Faker
            var complaintStatuses = Enum.GetValues(typeof(ComplaintStatus)).Cast<ComplaintStatus>().ToList();
            var categories = new[] {
                "Service Quality", "Fees & Charges", "Account Management",
                "Credit & Loans", "Transactions", "Customer Service",
                "Documentation", "Technical Issues"
            };

            var complaintsToAdd = targetCount - currentCount;
            var batchSize = 100;
            var batches = (int)Math.Ceiling((double)complaintsToAdd / batchSize);

            for (int batch = 0; batch < batches; batch++)
            {
                var currentBatchSize = Math.Min(batchSize, complaintsToAdd - (batch * batchSize));

                var faker = new Faker<Complaint>()
                    .RuleFor(c => c.ComplaintNumber, f => $"CMP-{DateTime.Now.Year}-{(currentCount + (batch * batchSize) + f.IndexFaker + 1):D4}")
                    .RuleFor(c => c.CustomerName, f => f.Name.FullName())
                    .RuleFor(c => c.CustomerIdDocument, f => f.Random.Number(10000000, 99999999).ToString())
                    .RuleFor(c => c.CustomerEmail, (f, c) => f.Internet.Email(c.CustomerName))
                    .RuleFor(c => c.CustomerPhone, f => $"+351{f.Random.Number(910000000, 969999999)}")
                    .RuleFor(c => c.SupervisedEntityId, f => f.PickRandom(entities).SupervisedEntityId)
                    .RuleFor(c => c.Description, f => f.Lorem.Paragraph(3))
                    .RuleFor(c => c.Category, f => f.PickRandom(categories))
                    .RuleFor(c => c.Status, f => f.PickRandom(complaintStatuses))
                    .RuleFor(c => c.ReceivedDate, f => f.Date.Between(DateTime.Now.AddYears(-1), DateTime.Now))
                    .RuleFor(c => c.ExternalReferenceId, f => $"EXT-{f.Random.Number(1000, 9999)}")
                    .RuleFor(c => c.CreatedDate, (f, c) => c.ReceivedDate)
                    .RuleFor(c => c.ModifiedDate, (f, c) => c.ReceivedDate);

                var complaints = faker.Generate(currentBatchSize);

                // Assign users based on status (simplified)
                foreach (var complaint in complaints)
                {
                    var f = new Faker();

                    switch (complaint.Status)
                    {
                        case ComplaintStatus.UnderValidation:
                            if (validators.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(f.Random.Int(1, 3));
                            }
                            break;

                        case ComplaintStatus.UnderLegalAnalysis:
                            if (validators.Any() && legalAnalysts.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(1);
                                complaint.ValidationCompletedDate = complaint.ValidationStartDate.Value.AddDays(2);
                                complaint.LegalAnalystUserId = f.PickRandom(legalAnalysts).UserId;
                                complaint.LegalAnalysisStartDate = complaint.ValidationCompletedDate.Value.AddDays(1);
                            }
                            break;

                        case ComplaintStatus.AwaitingManagerApproval:
                            if (validators.Any() && legalAnalysts.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(1);
                                complaint.ValidationCompletedDate = complaint.ValidationStartDate.Value.AddDays(2);
                                complaint.LegalAnalystUserId = f.PickRandom(legalAnalysts).UserId;
                                complaint.LegalAnalysisStartDate = complaint.ValidationCompletedDate.Value.AddDays(1);
                                complaint.LegalAnalysisCompletedDate = complaint.LegalAnalysisStartDate.Value.AddDays(5);
                            }
                            break;

                        case ComplaintStatus.ManagerApproved:
                        case ComplaintStatus.ManagerRejected:
                            if (validators.Any() && legalAnalysts.Any() && legalManagers.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(1);
                                complaint.ValidationCompletedDate = complaint.ValidationStartDate.Value.AddDays(2);
                                complaint.LegalAnalystUserId = f.PickRandom(legalAnalysts).UserId;
                                complaint.LegalAnalysisStartDate = complaint.ValidationCompletedDate.Value.AddDays(1);
                                complaint.LegalAnalysisCompletedDate = complaint.LegalAnalysisStartDate.Value.AddDays(5);
                                complaint.ManagerUserId = f.PickRandom(legalManagers).UserId;
                                complaint.ManagerReviewDate = complaint.LegalAnalysisCompletedDate.Value.AddDays(2);
                                complaint.ManagerApproved = complaint.Status == ComplaintStatus.ManagerApproved;
                            }
                            break;

                        case ComplaintStatus.UnderAdministrativeReview:
                            if (validators.Any() && legalAnalysts.Any() && legalManagers.Any() && adminUsers.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(1);
                                complaint.ValidationCompletedDate = complaint.ValidationStartDate.Value.AddDays(2);
                                complaint.LegalAnalystUserId = f.PickRandom(legalAnalysts).UserId;
                                complaint.LegalAnalysisStartDate = complaint.ValidationCompletedDate.Value.AddDays(1);
                                complaint.LegalAnalysisCompletedDate = complaint.LegalAnalysisStartDate.Value.AddDays(5);
                                complaint.ManagerUserId = f.PickRandom(legalManagers).UserId;
                                complaint.ManagerReviewDate = complaint.LegalAnalysisCompletedDate.Value.AddDays(2);
                                complaint.ManagerApproved = true;
                                complaint.AdministrativeUserId = f.PickRandom(adminUsers).UserId;
                                complaint.AdministrativeReviewStartDate = complaint.ManagerReviewDate.Value.AddDays(1);
                            }
                            break;

                        case ComplaintStatus.ResponseSent:
                        case ComplaintStatus.Closed:
                            if (validators.Any() && legalAnalysts.Any() && legalManagers.Any() && adminUsers.Any())
                            {
                                complaint.ValidationUserId = f.PickRandom(validators).UserId;
                                complaint.ValidationStartDate = complaint.ReceivedDate.AddDays(1);
                                complaint.ValidationCompletedDate = complaint.ValidationStartDate.Value.AddDays(2);
                                complaint.LegalAnalystUserId = f.PickRandom(legalAnalysts).UserId;
                                complaint.LegalAnalysisStartDate = complaint.ValidationCompletedDate.Value.AddDays(1);
                                complaint.LegalAnalysisCompletedDate = complaint.LegalAnalysisStartDate.Value.AddDays(5);
                                complaint.ManagerUserId = f.PickRandom(legalManagers).UserId;
                                complaint.ManagerReviewDate = complaint.LegalAnalysisCompletedDate.Value.AddDays(2);
                                complaint.ManagerApproved = true;
                                complaint.AdministrativeUserId = f.PickRandom(adminUsers).UserId;
                                complaint.AdministrativeReviewStartDate = complaint.ManagerReviewDate.Value.AddDays(1);
                                complaint.AdministrativeCompletedDate = complaint.AdministrativeReviewStartDate.Value.AddDays(f.Random.Int(2, 5));
                                complaint.ResponseToCustomer = f.Lorem.Paragraphs(2);
                                complaint.ResponseSentDate = complaint.AdministrativeCompletedDate;
                            }
                            break;
                    }

                    context.Complaints.Add(complaint);
                }

                // Save this batch
                context.SaveChanges();
            }
        }
    }
}
