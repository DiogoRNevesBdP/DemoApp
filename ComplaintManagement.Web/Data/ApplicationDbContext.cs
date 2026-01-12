using ComplaintManagement.Web.Models;
using System.Data.Entity;

namespace ComplaintManagement.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
            Database.SetInitializer(new DbInitializer());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintHistory> ComplaintHistories { get; set; }
        public DbSet<SupervisedEntity> SupervisedEntities { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure User
            modelBuilder.Entity<User>()
                .HasOptional(u => u.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(u => u.TeamId);

            // Configure Complaint
            modelBuilder.Entity<Complaint>()
                .HasRequired(c => c.SupervisedEntity)
                .WithMany(e => e.Complaints)
                .HasForeignKey(c => c.SupervisedEntityId);

            modelBuilder.Entity<Complaint>()
                .HasIndex(c => c.ComplaintNumber)
                .IsUnique();

            // Configure ComplaintHistory
            modelBuilder.Entity<ComplaintHistory>()
                .HasRequired(ch => ch.Complaint)
                .WithMany(c => c.History)
                .HasForeignKey(ch => ch.ComplaintId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ComplaintHistory>()
                .HasRequired(ch => ch.User)
                .WithMany(u => u.ComplaintHistories)
                .HasForeignKey(ch => ch.UserId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
