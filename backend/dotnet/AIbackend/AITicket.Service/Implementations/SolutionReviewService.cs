
using AITicket.Models.DTOs.Solutions;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class SolutionReviewService : ISolutionReviewService
    {
        private readonly ISolutionReviewRepository _reviewRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly ITechnicianRepository _technicianRepository;
        private readonly ITeamHeadRepository _teamHeadRepository;
        private readonly IUserRepository _userRepository;
        private readonly IComplaintRepository _complaintRepository;

        private readonly IGenericRepository<TicketHistory> _historyRepository;
        private readonly IGenericRepository<Notification> _notificationRepository;

        public SolutionReviewService(
            ISolutionReviewRepository reviewRepository,
            ITicketRepository ticketRepository,
            ITechnicianRepository technicianRepository,
            ITeamHeadRepository teamHeadRepository,
            IUserRepository userRepository,
            IComplaintRepository complaintRepository,
            IGenericRepository<TicketHistory> historyRepository,
            IGenericRepository<Notification> notificationRepository)
        {
            _reviewRepository = reviewRepository;
            _ticketRepository = ticketRepository;
            _technicianRepository = technicianRepository;
            _teamHeadRepository = teamHeadRepository;
            _userRepository = userRepository;
            _complaintRepository = complaintRepository;
            _historyRepository = historyRepository;
            _notificationRepository = notificationRepository;
        }

        // ==========================================
        // 1. Technician Submits a Solution
        // ==========================================

        public async Task<SolutionReviewResponseDto> SubmitSolutionAsync(
            int ticketId,
            string technicianUserId,
            SubmitSolutionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(technicianUserId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated technician user ID is required.");
            }

            var description = dto.SolutionDescription?.Trim();

            if (string.IsNullOrWhiteSpace(description) ||
                description.Length < 10 ||
                description.Length > 3000)
            {
                throw new InvalidOperationException(
                    "Solution description must contain between 10 and 3000 characters.");
            }

            // 1. Retrieve ticket with assignment details.
            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            // 2. Verify technician account.
            var user = await _userRepository
                .GetByIdAsync(technicianUserId);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Technician account is inactive or does not exist.");
            }

            var technician = await _technicianRepository
                .GetByUserIdAsync(technicianUserId);

            if (technician == null)
            {
                throw new UnauthorizedAccessException(
                    "The current user is not registered as a technician.");
            }

            // 3. Verify active ticket assignment.
            var activeAssignment = ticket.Assignments
                .FirstOrDefault(a => a.UnassignedAt == null);

            if (activeAssignment == null ||
                activeAssignment.TechnicianId != technician.TechnicianId)
            {
                throw new UnauthorizedAccessException(
                    "Only the technician currently assigned to this ticket can submit a solution.");
            }

            // 4. Verify ticket status.
            if (ticket.Status != "InProgress")
            {
                throw new InvalidOperationException(
                    "A solution can only be submitted for a ticket that is InProgress.");
            }

            // 5. Retrieve responsible Team Head.
            var teamHead = await _teamHeadRepository
                .GetTeamHeadByTeamIdAsync(ticket.TeamId);

            if (teamHead == null)
            {
                throw new InvalidOperationException(
                    "No Team Head is assigned to this ticket's team.");
            }

            var teamHeadUser = await _userRepository
                .GetByIdAsync(teamHead.UserId);

            if (teamHeadUser == null || !teamHeadUser.IsActive)
            {
                throw new InvalidOperationException(
                    "The responsible Team Head account is inactive or does not exist.");
            }

            // 6. Prevent duplicate pending or approved submissions.
            var latestReview = await _reviewRepository
                .GetLatestReviewAsync(ticketId);

            if (latestReview?.ReviewStatus == "Pending")
            {
                throw new InvalidOperationException(
                    "A solution is already awaiting Team Head review.");
            }

            if (latestReview?.ReviewStatus == "Approved")
            {
                throw new InvalidOperationException(
                    "This ticket already has an approved solution.");
            }

            var now = DateTime.UtcNow;

            // 7. Create solution review.
            var review = new SolutionReview
            {
                TicketId = ticketId,
                TechnicianId = technician.TechnicianId,
                ReviewedByTeamHeadId = teamHead.TeamHeadId,
                SolutionDescription = description,
                ReviewStatus = "Pending",
                ReviewRemarks = null,
                SubmittedAt = now,
                ReviewedAt = null,

                // Populate navigation properties for response mapping.
                Technician = technician
            };

            review.Technician.User = user;

            await _reviewRepository.AddAsync(review);

            // 8. Change ticket status.
            var previousStatus = ticket.Status;

            ticket.Status = "PendingReview";
            ticket.UpdatedAt = now;

            _ticketRepository.Update(ticket);

            // 9. Record ticket status history.
            await _historyRepository.AddAsync(new TicketHistory
            {
                TicketId = ticketId,
                PreviousStatus = previousStatus,
                NewStatus = "PendingReview",
                ChangedByUserId = technicianUserId,
                Remarks = "Technician submitted a solution for Team Head review.",
                ChangedAt = now
            });

            // 10. Notify responsible Team Head.
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = teamHead.UserId,
                TicketId = ticketId,
                Title = "Solution Awaiting Review",
                Message =
                    $"Technician {user.FullName} submitted a solution for ticket {ticket.TicketNumber}.",
                NotificationType = "SolutionReview",
                IsRead = false,
                CreatedAt = now
            });

            // 11. Save all changes.
            await _reviewRepository.SaveChangesAsync();

            return MapToDto(review);
        }

        // ==========================================
        // 2. Team Head Approves or Rejects Solution
        // ==========================================

        public async Task<SolutionReviewResponseDto> ReviewSolutionAsync(
            int ticketId,
            string teamHeadUserId,
            ReviewSolutionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(teamHeadUserId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated Team Head user ID is required.");
            }

            var reviewStatus = dto.ReviewStatus?.Trim();

            if (reviewStatus != "Approved" &&
                reviewStatus != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            var remarks = dto.ReviewRemarks?.Trim();

            if (remarks?.Length > 1000)
            {
                throw new InvalidOperationException(
                    "Review remarks cannot exceed 1000 characters.");
            }

            // 1. Retrieve ticket.
            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            // 2. Verify Team Head account.
            var teamHeadUser = await _userRepository
                .GetByIdAsync(teamHeadUserId);

            if (teamHeadUser == null || !teamHeadUser.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Team Head account is inactive or does not exist.");
            }

            var teamHead = await _teamHeadRepository
                .GetByUserIdAsync(teamHeadUserId);

            if (teamHead == null)
            {
                throw new UnauthorizedAccessException(
                    "The current user is not registered as a Team Head.");
            }

            // 3. Verify Team Head owns the ticket's team.
            if (teamHead.TeamId != ticket.TeamId)
            {
                throw new UnauthorizedAccessException(
                    "You cannot review solutions for tickets belonging to another team.");
            }

            // 4. Retrieve latest solution submission.
            var review = await _reviewRepository
                .GetLatestReviewAsync(ticketId);

            if (review == null)
            {
                throw new InvalidOperationException(
                    "No solution has been submitted for this ticket.");
            }

            if (review.ReviewedByTeamHeadId != teamHead.TeamHeadId)
            {
                throw new UnauthorizedAccessException(
                    "This solution is assigned to another Team Head for review.");
            }

            if (review.ReviewStatus != "Pending" ||
                review.ReviewedAt != null)
            {
                throw new InvalidOperationException(
                    "This solution has already been reviewed or is no longer pending.");
            }

            if (ticket.Status != "PendingReview")
            {
                throw new InvalidOperationException(
                    "The ticket is not awaiting solution review.");
            }

            // 5. Retrieve customer and technician details.
            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(ticket.ComplaintId);

            if (complaint?.Customer == null)
            {
                throw new InvalidOperationException(
                    "Customer details could not be found.");
            }

            var technician = await _technicianRepository
                .GetTechnicianWithDetailsAsync(review.TechnicianId);

            if (technician == null)
            {
                throw new InvalidOperationException(
                    "The submitting technician could not be found.");
            }

            var now = DateTime.UtcNow;
            var previousStatus = ticket.Status;

            // 6. Update solution review.
            review.ReviewStatus = reviewStatus;
            review.ReviewRemarks = remarks;
            review.ReviewedAt = now;

            _reviewRepository.Update(review);

            // 7. Update ticket status.
            if (reviewStatus == "Approved")
            {
                ticket.Status = "Resolved";
                ticket.ResolvedAt = now;
            }
            else
            {
                ticket.Status = "InProgress";
                ticket.ResolvedAt = null;
            }

            ticket.UpdatedAt = now;

            _ticketRepository.Update(ticket);

            // 8. Record status history.
            await _historyRepository.AddAsync(new TicketHistory
            {
                TicketId = ticketId,
                PreviousStatus = previousStatus,
                NewStatus = ticket.Status,
                ChangedByUserId = teamHeadUserId,
                Remarks = string.IsNullOrWhiteSpace(remarks)
                    ? $"Team Head {reviewStatus.ToLowerInvariant()} the submitted solution."
                    : remarks,
                ChangedAt = now
            });

            // 9. Notify technician.
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = technician.UserId,
                TicketId = ticketId,
                Title = reviewStatus == "Approved"
                    ? "Solution Approved"
                    : "Solution Rejected",
                Message = reviewStatus == "Approved"
                    ? $"Your solution for ticket {ticket.TicketNumber} has been approved."
                    : $"Your solution for ticket {ticket.TicketNumber} was rejected. Please review the remarks and work on the ticket again.",
                NotificationType = "SolutionReview",
                IsRead = false,
                CreatedAt = now
            });

            // 10. Notify customer.
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = complaint.Customer.UserId,
                TicketId = ticketId,
                Title = reviewStatus == "Approved"
                    ? "Ticket Solution Approved"
                    : "Ticket Requires Further Work",
                Message = reviewStatus == "Approved"
                    ? $"The solution for your ticket {ticket.TicketNumber} has been approved."
                    : $"The proposed solution for ticket {ticket.TicketNumber} requires further work.",
                NotificationType = "SolutionReview",
                IsRead = false,
                CreatedAt = now
            });

            // 11. Save all changes.
            await _reviewRepository.SaveChangesAsync();

            return MapToDto(review);
        }

        // ==========================================
        // 3. Retrieve Ticket Solution Review History
        // ==========================================

        public async Task<IEnumerable<SolutionReviewResponseDto>>
            GetTicketReviewsAsync(
                int ticketId,
                string requesterUserId)
        {
            if (string.IsNullOrWhiteSpace(requesterUserId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated user ID is required.");
            }

            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            var requester = await _userRepository
                .GetByIdAsync(requesterUserId);

            if (requester == null || !requester.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "User account is inactive or does not exist.");
            }

            var technician = await _technicianRepository
                .GetByUserIdAsync(requesterUserId);

            var teamHead = await _teamHeadRepository
                .GetByUserIdAsync(requesterUserId);

            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(ticket.ComplaintId);

            bool isCustomer =
                complaint?.Customer?.UserId == requesterUserId;

            bool isAssignedTechnician =
                technician != null &&
                ticket.Assignments.Any(a =>
                    a.TechnicianId == technician.TechnicianId);

            bool isResponsibleTeamHead =
                teamHead != null &&
                teamHead.TeamId == ticket.TeamId;

            if (!isCustomer &&
                !isAssignedTechnician &&
                !isResponsibleTeamHead)
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to view this ticket's solution reviews.");
            }

            var reviews = await _reviewRepository
                .GetTicketReviewsAsync(ticketId);

            return reviews.Select(MapToDto);
        }

        // ==========================================
        // 4. Retrieve Team Head Pending Review Queue
        // ==========================================

        public async Task<IEnumerable<SolutionReviewResponseDto>>
            GetTeamHeadReviewsAsync(string teamHeadUserId)
        {
            if (string.IsNullOrWhiteSpace(teamHeadUserId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated Team Head user ID is required.");
            }

            var teamHead = await _teamHeadRepository
                .GetByUserIdAsync(teamHeadUserId);

            if (teamHead == null)
            {
                throw new UnauthorizedAccessException(
                    "The current user is not registered as a Team Head.");
            }

            var user = await _userRepository
                .GetByIdAsync(teamHeadUserId);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Team Head account is inactive or does not exist.");
            }

            var reviews = await _reviewRepository
                .GetTeamHeadReviewsAsync(teamHead.TeamHeadId);

            return reviews
                .Where(r =>
                    r.ReviewStatus == "Pending" &&
                    r.ReviewedAt == null)
                .Select(MapToDto);
        }

        // ==========================================
        // 5. Map Entity to Response DTO
        // ==========================================

        private static SolutionReviewResponseDto MapToDto(
            SolutionReview review)
        {
            return new SolutionReviewResponseDto
            {
                SolutionReviewId = review.SolutionReviewId,
                TicketId = review.TicketId,

                TechnicianName =
                    review.Technician?.User?.FullName ?? string.Empty,

                SolutionDescription = review.SolutionDescription,
                ReviewStatus = review.ReviewStatus,
                ReviewRemarks = review.ReviewRemarks,
                SubmittedAt = review.SubmittedAt,
                ReviewedAt = review.ReviewedAt
            };
        }
    }
}
