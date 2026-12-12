
using AITicket.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Data.Context
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Entity DbSets
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<TeamHead> TeamHeads => Set<TeamHead>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Complaint> Complaints => Set<Complaint>();
        public DbSet<ComplaintAttachment> ComplaintAttachments => Set<ComplaintAttachment>();
        public DbSet<VoiceCall> VoiceCalls => Set<VoiceCall>();
        public DbSet<ConversationMessage> ConversationMessages => Set<ConversationMessage>();
        public DbSet<ComplaintSummary> ComplaintSummaries => Set<ComplaintSummary>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<TicketAssignment> TicketAssignments => Set<TicketAssignment>();
        public DbSet<TicketHistory> TicketHistories => Set<TicketHistory>();
        public DbSet<SolutionReview> SolutionReviews => Set<SolutionReview>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Customer (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Customer)
                .WithOne(c => c.User)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - TeamHead (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.TeamHead)
                .WithOne(th => th.User)
                .HasForeignKey<TeamHead>(th => th.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Technician (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Technician)
                .WithOne(t => t.User)
                .HasForeignKey<Technician>(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team - TeamHead (One-to-One)
            modelBuilder.Entity<Team>()
                .HasOne(t => t.TeamHead)
                .WithOne(th => th.Team)
                .HasForeignKey<TeamHead>(th => th.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team - Technicians (One-to-Many)
            modelBuilder.Entity<Team>()
                .HasMany(t => t.Technicians)
                .WithOne(t => t.Team)
                .HasForeignKey(t => t.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer - Complaints (One-to-Many)
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Complaints)
                .WithOne(c => c.Customer)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - Complaints (One-to-Many)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Complaints)
                .WithOne(c => c.Product)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - Attachments (One-to-Many)
            modelBuilder.Entity<Complaint>()
                .HasMany(c => c.Attachments)
                .WithOne(a => a.Complaint)
                .HasForeignKey(a => a.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - VoiceCalls (One-to-Many)
            modelBuilder.Entity<Complaint>()
                .HasMany(c => c.VoiceCalls)
                .WithOne(v => v.Complaint)
                .HasForeignKey(v => v.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // VoiceCall - ConversationMessages (One-to-Many)
            modelBuilder.Entity<VoiceCall>()
                .HasMany(v => v.ConversationMessages)
                .WithOne(m => m.VoiceCall)
                .HasForeignKey(m => m.VoiceCallId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - ComplaintSummary (One-to-One)
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.ComplaintSummary)
                .WithOne(s => s.Complaint)
                .HasForeignKey<ComplaintSummary>(s => s.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - Ticket (One-to-One)
            modelBuilder.Entity<Complaint>()
                .HasOne<Ticket>()
                .WithOne(t => t.Complaint)
                .HasForeignKey<Ticket>(t => t.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - TicketAssignments (One-to-Many)
            modelBuilder.Entity<Ticket>()
                .HasMany(t => t.Assignments)
                .WithOne(a => a.Ticket)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Technician - TicketAssignments (One-to-Many)
            modelBuilder.Entity<Technician>()
                .HasMany<TicketAssignment>()
                .WithOne(a => a.Technician)
                .HasForeignKey(a => a.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeamHead - TicketAssignments (One-to-Many)
            modelBuilder.Entity<TeamHead>()
                .HasMany<TicketAssignment>()
                .WithOne(a => a.AssignedByTeamHead)
                .HasForeignKey(a => a.AssignedByTeamHeadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - TicketHistory (One-to-Many)
            modelBuilder.Entity<Ticket>()
                .HasMany(t => t.TicketHistories)
                .WithOne(h => h.Ticket)
                .HasForeignKey(h => h.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - SolutionReviews (One-to-Many)
            modelBuilder.Entity<Ticket>()
                .HasMany(t => t.SolutionReviews)
                .WithOne(r => r.Ticket)
                .HasForeignKey(r => r.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeamHead - SolutionReviews (One-to-Many)
            modelBuilder.Entity<TeamHead>()
                .HasMany<SolutionReview>()
                .WithOne(r => r.ReviewedByTeamHead)
                .HasForeignKey(r => r.ReviewedByTeamHeadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - Notifications (One-to-Many, optional ticket)
            modelBuilder.Entity<Ticket>()
                .HasMany<Notification>()
                .WithOne(n => n.Ticket)
                .HasForeignKey(n => n.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Notifications (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany<Notification>()
                .WithOne()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - TicketHistory (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany<TicketHistory>()
                .WithOne()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - AuditLogs (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany<AuditLog>()
                .WithOne()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraints
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            modelBuilder.Entity<Team>()
                .HasIndex(t => t.TeamName)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();

            // Non-null provider call IDs must be unique
            modelBuilder.Entity<VoiceCall>()
                .HasIndex(v => v.ProviderCallId)
                .IsUnique()
                .HasFilter("[ProviderCallId] IS NOT NULL");
        }
    }
}
