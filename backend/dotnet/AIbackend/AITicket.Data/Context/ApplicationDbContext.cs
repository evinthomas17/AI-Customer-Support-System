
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

        public DbSet<Customer> Customers { get; set; } = null!;

        public DbSet<Team> Teams { get; set; } = null!;

        public DbSet<TeamHead> TeamHeads { get; set; } = null!;

        public DbSet<Technician> Technicians { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<Complaint> Complaints { get; set; } = null!;

        public DbSet<ComplaintAttachment> ComplaintAttachments { get; set; } = null!;

        public DbSet<VoiceCall> VoiceCalls { get; set; } = null!;

        public DbSet<ConversationMessage> ConversationMessages { get; set; } = null!;

        public DbSet<ComplaintSummary> ComplaintSummaries { get; set; } = null!;

        public DbSet<Ticket> Tickets { get; set; } = null!;

        public DbSet<TicketAssignment> TicketAssignments { get; set; } = null!;

        public DbSet<TicketHistory> TicketHistories { get; set; } = null!;

        public DbSet<SolutionReview> SolutionReviews { get; set; } = null!;

        public DbSet<Notification> Notifications { get; set; } = null!;

        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        public DbSet<IntegrationOutbox> IntegrationOutbox { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Customer: One-to-One
            modelBuilder.Entity<User>()
                .HasOne(u => u.Customer)
                .WithOne(c => c.User)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - TeamHead: One-to-One
            modelBuilder.Entity<User>()
                .HasOne(u => u.TeamHead)
                .WithOne(th => th.User)
                .HasForeignKey<TeamHead>(th => th.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Technician: One-to-One
            modelBuilder.Entity<User>()
                .HasOne(u => u.Technician)
                .WithOne(t => t.User)
                .HasForeignKey<Technician>(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team - TeamHead: One-to-One
            modelBuilder.Entity<Team>()
                .HasOne(t => t.TeamHead)
                .WithOne(th => th.Team)
                .HasForeignKey<TeamHead>(th => th.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team - Technicians: One-to-Many
            modelBuilder.Entity<Technician>()
                .HasOne(t => t.Team)
                .WithMany(team => team.Technicians)
                .HasForeignKey(t => t.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer - Complaints: One-to-Many
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Customer)
                .WithMany(customer => customer.Complaints)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - Complaints: One-to-Many
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Product)
                .WithMany(product => product.Complaints)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - Attachments: One-to-Many
            modelBuilder.Entity<ComplaintAttachment>()
                .HasOne(a => a.Complaint)
                .WithMany(c => c.Attachments)
                .HasForeignKey(a => a.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - VoiceCalls: One-to-Many
            modelBuilder.Entity<VoiceCall>()
                .HasOne(vc => vc.Complaint)
                .WithMany(c => c.VoiceCalls)
                .HasForeignKey(vc => vc.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // VoiceCall - ConversationMessages: One-to-Many
            modelBuilder.Entity<ConversationMessage>()
                .HasOne(cm => cm.VoiceCall)
                .WithMany(vc => vc.ConversationMessages)
                .HasForeignKey(cm => cm.VoiceCallId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - ComplaintSummary: One-to-One
            modelBuilder.Entity<ComplaintSummary>()
                .HasOne(cs => cs.Complaint)
                .WithOne(c => c.ComplaintSummary)
                .HasForeignKey<ComplaintSummary>(cs => cs.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - Ticket: One-to-One
            // Complaint has no Ticket navigation property.
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Complaint)
                .WithOne()
                .HasForeignKey<Ticket>(t => t.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Team - Tickets: One-to-Many
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Team)
                .WithMany()
                .HasForeignKey(t => t.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - TicketAssignments: One-to-Many
            modelBuilder.Entity<TicketAssignment>()
                .HasOne(a => a.Ticket)
                .WithMany(t => t.Assignments)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Technician - TicketAssignments: One-to-Many
            modelBuilder.Entity<TicketAssignment>()
                .HasOne(a => a.Technician)
                .WithMany(t => t.TicketAssignments)
                .HasForeignKey(a => a.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeamHead - TicketAssignments: One-to-Many
            modelBuilder.Entity<TicketAssignment>()
                .HasOne(a => a.AssignedByTeamHead)
                .WithMany(th => th.TicketAssignments)
                .HasForeignKey(a => a.AssignedByTeamHeadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - TicketHistories: One-to-Many
            modelBuilder.Entity<TicketHistory>()
                .HasOne(h => h.Ticket)
                .WithMany(t => t.TicketHistories)
                .HasForeignKey(h => h.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - SolutionReviews: One-to-Many
            modelBuilder.Entity<SolutionReview>()
                .HasOne(sr => sr.Ticket)
                .WithMany(t => t.SolutionReviews)
                .HasForeignKey(sr => sr.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeamHead - SolutionReviews: One-to-Many
            modelBuilder.Entity<SolutionReview>()
                .HasOne(sr => sr.ReviewedByTeamHead)
                .WithMany(th => th.SolutionReviews)
                .HasForeignKey(sr => sr.ReviewedByTeamHeadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Technician - SolutionReviews: Many-to-One
            modelBuilder.Entity<SolutionReview>()
                .HasOne(sr => sr.Technician)
                .WithMany()
                .HasForeignKey(sr => sr.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Notifications: One-to-Many
            modelBuilder.Entity<Notification>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - Notifications: One-to-Many
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Ticket)
                .WithMany()
                .HasForeignKey(n => n.TicketId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // User - TicketHistory: One-to-Many
            modelBuilder.Entity<TicketHistory>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - AuditLogs: One-to-Many
            modelBuilder.Entity<AuditLog>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - RefreshTokens: One-to-Many
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany()
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique RefreshToken Hash Index
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.TokenHash)
                .IsUnique();

            // Unique indexes
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            modelBuilder.Entity<Team>()
                .HasIndex(t => t.TeamName)
                .IsUnique();

            modelBuilder.Entity<TicketAssignment>()
                .HasIndex(a => new { a.TicketId, a.UnassignedAt })
                .IsUnique()
                .HasFilter("[UnassignedAt] IS NULL");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();

            modelBuilder.Entity<VoiceCall>()
                .HasIndex(vc => vc.ProviderCallId)
                .IsUnique()
                .HasFilter("[ProviderCallId] IS NOT NULL");

            // Integration Outbox - Unique event identifier
            modelBuilder.Entity<IntegrationOutbox>()
                .HasIndex(o => o.ExternalEventId)
                .IsUnique();
        }
    }
}
