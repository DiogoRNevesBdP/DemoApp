using ComplaintManagement.Web.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Security.Cryptography;
using System.Text;

namespace ComplaintManagement.Web.Data
{
    public class DbInitializer : CreateDatabaseIfNotExists<ApplicationDbContext>
    {
        protected override void Seed(ApplicationDbContext context)
        {
            // Create Teams
            var teams = new List<Team>
            {
                new Team
                {
                    TeamName = "Validation Team",
                    TeamType = TeamType.ValidationTeam,
                    Description = "Initial validation of complaints",
                    IsActive = true
                },
                new Team
                {
                    TeamName = "Legal Team",
                    TeamType = TeamType.LegalTeam,
                    Description = "Technical legal analysis of complaints",
                    IsActive = true
                },
                new Team
                {
                    TeamName = "Administrative Team",
                    TeamType = TeamType.AdministrativeTeam,
                    Description = "Administrative processing and customer responses",
                    IsActive = true
                }
            };

            teams.ForEach(t => context.Teams.Add(t));
            context.SaveChanges();

            // Create Users
            var users = new List<User>
            {
                new User
                {
                    Username = "admin",
                    FullName = "System Administrator",
                    Email = "admin@centralbank.gov",
                    PasswordHash = HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "validator1",
                    FullName = "Maria Silva",
                    Email = "maria.silva@centralbank.gov",
                    PasswordHash = HashPassword("Validator@123"),
                    Role = UserRole.ValidationTeamMember,
                    TeamId = 1,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "validator2",
                    FullName = "João Santos",
                    Email = "joao.santos@centralbank.gov",
                    PasswordHash = HashPassword("Validator@123"),
                    Role = UserRole.ValidationTeamMember,
                    TeamId = 1,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "legal1",
                    FullName = "Ana Costa",
                    Email = "ana.costa@centralbank.gov",
                    PasswordHash = HashPassword("Legal@123"),
                    Role = UserRole.LegalTeamMember,
                    TeamId = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "legal2",
                    FullName = "Carlos Oliveira",
                    Email = "carlos.oliveira@centralbank.gov",
                    PasswordHash = HashPassword("Legal@123"),
                    Role = UserRole.LegalTeamMember,
                    TeamId = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "legalmanager",
                    FullName = "Pedro Ferreira",
                    Email = "pedro.ferreira@centralbank.gov",
                    PasswordHash = HashPassword("Manager@123"),
                    Role = UserRole.LegalManager,
                    TeamId = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "admin1",
                    FullName = "Sofia Pereira",
                    Email = "sofia.pereira@centralbank.gov",
                    PasswordHash = HashPassword("Admin@123"),
                    Role = UserRole.AdministrativeTeamMember,
                    TeamId = 3,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new User
                {
                    Username = "admin2",
                    FullName = "Ricardo Alves",
                    Email = "ricardo.alves@centralbank.gov",
                    PasswordHash = HashPassword("Admin@123"),
                    Role = UserRole.AdministrativeTeamMember,
                    TeamId = 3,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            };

            users.ForEach(u => context.Users.Add(u));
            context.SaveChanges();

            // Create Supervised Entities
            var entities = new List<SupervisedEntity>
            {
                new SupervisedEntity
                {
                    EntityName = "Banco Nacional",
                    EntityCode = "BN001",
                    EntityType = "Bank",
                    IsActive = true
                },
                new SupervisedEntity
                {
                    EntityName = "Banco Regional",
                    EntityCode = "BR002",
                    EntityType = "Bank",
                    IsActive = true
                },
                new SupervisedEntity
                {
                    EntityName = "Caixa Econômica Popular",
                    EntityCode = "CE003",
                    EntityType = "Savings Bank",
                    IsActive = true
                },
                new SupervisedEntity
                {
                    EntityName = "Financeira Crédito Fácil",
                    EntityCode = "FC004",
                    EntityType = "Finance Company",
                    IsActive = true
                }
            };

            entities.ForEach(e => context.SupervisedEntities.Add(e));
            context.SaveChanges();

            // Create Sample Complaints
            var complaints = new List<Complaint>
            {
                new Complaint
                {
                    ComplaintNumber = "CMP-2026-0001",
                    CustomerName = "António Rodrigues",
                    CustomerIdDocument = "12345678",
                    CustomerEmail = "antonio.rodrigues@email.com",
                    CustomerPhone = "+351912345678",
                    SupervisedEntityId = 1,
                    Description = "Cobrança indevida de taxas não acordadas no contrato de abertura de conta.",
                    Category = "Taxas e Comissões",
                    Status = ComplaintStatus.Imported,
                    ReceivedDate = DateTime.Now.AddDays(-2),
                    CreatedDate = DateTime.Now.AddDays(-2),
                    ModifiedDate = DateTime.Now.AddDays(-2),
                    ExternalReferenceId = "EXT-001"
                },
                new Complaint
                {
                    ComplaintNumber = "CMP-2026-0002",
                    CustomerName = "Beatriz Martins",
                    CustomerIdDocument = "87654321",
                    CustomerEmail = "beatriz.martins@email.com",
                    CustomerPhone = "+351923456789",
                    SupervisedEntityId = 2,
                    Description = "Recusa de crédito sem justificação adequada e sem notificação prévia.",
                    Category = "Crédito",
                    Status = ComplaintStatus.UnderValidation,
                    ReceivedDate = DateTime.Now.AddDays(-5),
                    ValidationStartDate = DateTime.Now.AddDays(-4),
                    ValidationUserId = 2,
                    CreatedDate = DateTime.Now.AddDays(-5),
                    ModifiedDate = DateTime.Now.AddDays(-4),
                    ExternalReferenceId = "EXT-002"
                },
                new Complaint
                {
                    ComplaintNumber = "CMP-2026-0003",
                    CustomerName = "Carlos Ferreira",
                    CustomerIdDocument = "11223344",
                    CustomerEmail = "carlos.ferreira@email.com",
                    CustomerPhone = "+351934567890",
                    SupervisedEntityId = 3,
                    Description = "Demora excessiva no processamento de transferência internacional.",
                    Category = "Operações Bancárias",
                    Status = ComplaintStatus.Imported,
                    ReceivedDate = DateTime.Now.AddDays(-1),
                    CreatedDate = DateTime.Now.AddDays(-1),
                    ModifiedDate = DateTime.Now.AddDays(-1),
                    ExternalReferenceId = "EXT-003"
                }
            };

            complaints.ForEach(c => context.Complaints.Add(c));
            context.SaveChanges();

            base.Seed(context);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
