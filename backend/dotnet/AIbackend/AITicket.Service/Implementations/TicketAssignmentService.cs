
using AITicket.Models.DTOs.Assignments;
using AITicket.Models.DTOs.Ticket;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class TicketAssignmentService : ITicketAssignmentService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly ITicketAssignmentRepository _assignmentRepository;
        private readonly ITeamHeadRepository _teamHeadRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly ITechnicianRepository _technicianRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly IUserRepository _userRepository;

        private readonly IGenericRepository<TicketHistory> _historyRepository;
        private readonly IGenericRepository<Notification> _notificationRepository;

        public TicketAssignmentService(
            ITicketRepository ticketRepository,
            ITicketAssignmentRepository assignmentRepository,
            ITeamHeadRepository teamHeadRepository,
            ITeamRepository teamRepository,
            ITechnicianRepository technicianRepository,
            IComplaintRepository complaintRepository,
            IUserRepository userRepository,
            IGenericRepository<TicketHistory> historyRepository,
            IGenericRepository<Notification> notificationRepository)
        {
            _ticketRepository = ticketRepository;
            _assignmentRepository = assignmentRepository;
            _teamHeadRepository = teamHeadRepository;
            _teamRepository = teamRepository;
            _technicianRepository = technicianRepository;
            _complaintRepository = complaintRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
            _notificationRepository = notificationRepository;
        }

        // First-time ticket assignment.
        public async Task<TicketAssignmentResponseDto> AssignTicketAsync(
            int ticketId,
            string teamHeadUserId,
            CreateTicketAssignmentDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var activeAssignment =
                await _assignmentRepository.GetActiveAssignmentAsync(ticketId);

            if (activeAssignment != null)
            {
                throw new InvalidOperationException(
                    "This ticket already has an active assignment. Use reassignment instead.");
            }

            return await CreateAssignmentAsync(
                ticketId,
                teamHeadUserId,
                dto.TechnicianId,
                dto.Remarks,
                null);
        }

        // Reassign an existing ticket.
        public async Task<TicketAssignmentResponseDto> ReassignTicketAsync(
            int ticketId,
            string teamHeadUserId,
            TicketAssignmentRequestDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var activeAssignment =
                await _assignmentRepository.GetActiveAssignmentAsync(ticketId);

            if (activeAssignment == null)
            {
                throw new InvalidOperationException(
                    "This ticket does not have an active assignment to reassign.");
            }

            return await CreateAssignmentAsync(
                ticketId,
                teamHeadUserId,
                dto.NewTechnicianId,
                dto.Remarks,
                activeAssignment);
        }

        private async Task<TicketAssignmentResponseDto> CreateAssignmentAsync(
            int ticketId,
            string teamHeadUserId,
            int technicianId,
            string? remarks,
            TicketAssignment? previousAssignment)
        {
            if (string.IsNullOrWhiteSpace(teamHeadUserId))
            {
                throw new UnauthorizedAccessException(
                    "The authenticated Team Head user ID is required.");
            }

            // 1. Retrieve ticket.
            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            bool isReassignment = previousAssignment != null;

            // 2. Validate ticket status.
            if (!isReassignment &&
                ticket.Status != "Open" &&
                ticket.Status != "Reopened")
            {
                throw new InvalidOperationException(
                    "Only Open or Reopened tickets can receive their first assignment.");
            }

            if (isReassignment &&
                ticket.Status != "Assigned" &&
                ticket.Status != "InProgress")
            {
                throw new InvalidOperationException(
                    "This ticket cannot be reassigned in its current status.");
            }

            // 3. Retrieve authenticated Team Head profile.
            var teamHead = await _teamHeadRepository
                .GetByUserIdAsync(teamHeadUserId);

            if (teamHead == null)
            {
                throw new UnauthorizedAccessException(
                    "The current user is not registered as a Team Head.");
            }

            // 4. Verify the Team Head account.
            var teamHeadUser = await _userRepository
                .GetByIdAsync(teamHeadUserId);

            if (teamHeadUser == null || !teamHeadUser.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "The Team Head account is inactive or does not exist.");
            }

            // 5. Verify the ticket's support team.
            var team = await _teamRepository
                .GetByIdAsync(ticket.TeamId);

            if (team == null || !team.IsActive)
            {
                throw new InvalidOperationException(
                    "The ticket's support team is inactive or does not exist.");
            }

            // 6. Confirm that this Team Head owns the ticket's team.
            if (teamHead.TeamId != ticket.TeamId)
            {
                throw new UnauthorizedAccessException(
                    "You cannot assign tickets belonging to another team.");
            }

            // 7. Retrieve selected technician.
            var technician = await _technicianRepository
                .GetTechnicianWithDetailsAsync(technicianId);

            if (technician == null)
            {
                throw new KeyNotFoundException("Technician not found.");
            }

            // 8. Confirm technician belongs to the ticket's team.
            if (technician.TeamId != ticket.TeamId)
            {
                throw new UnauthorizedAccessException(
                    "The technician must belong to the team responsible for this ticket.");
            }

            if (!technician.IsAvailable)
            {
                throw new InvalidOperationException(
                    "The selected technician is not available.");
            }

            // 9. Verify technician account.
            var technicianUser = await _userRepository
                .GetByIdAsync(technician.UserId);

            if (technicianUser == null || !technicianUser.IsActive)
            {
                throw new InvalidOperationException(
                    "The technician account is inactive or does not exist.");
            }

            // 10. Validate remarks.
            if (remarks?.Length > 500)
            {
                throw new InvalidOperationException(
                    "Remarks cannot exceed 500 characters.");
            }

            remarks = string.IsNullOrWhiteSpace(remarks)
                ? null
                : remarks.Trim();

            // 11. Retrieve customer details.
            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(ticket.ComplaintId);

            if (complaint?.Customer == null)
            {
                throw new InvalidOperationException(
                    "Customer details could not be found for this ticket.");
            }

            // 12. Validate previous assignment during reassignment.
            User? previousTechnicianUser = null;

            var now = DateTime.UtcNow;

            if (previousAssignment != null)
            {
                if (previousAssignment.TicketId != ticketId ||
                    previousAssignment.UnassignedAt != null)
                {
                    throw new InvalidOperationException(
                        "The previous assignment is no longer active.");
                }

                if (previousAssignment.TechnicianId == technicianId)
                {
                    throw new InvalidOperationException(
                        "The ticket is already assigned to this technician.");
                }

                var previousTechnician =
                    await _technicianRepository.GetTechnicianWithDetailsAsync(
                        previousAssignment.TechnicianId);

                if (previousTechnician == null ||
                    previousTechnician.TeamId != ticket.TeamId)
                {
                    throw new InvalidOperationException(
                        "The previous assignment does not belong to the ticket's team.");
                }

                previousTechnicianUser = await _userRepository
                    .GetByIdAsync(previousTechnician.UserId);

                // Close old assignment, but preserve its record.
                previousAssignment.UnassignedAt = now;

                _assignmentRepository.Update(previousAssignment);
            }

            // 13. Create new assignment.
            var assignment = new TicketAssignment
            {
                TicketId = ticketId,
                TechnicianId = technicianId,
                AssignedByTeamHeadId = teamHead.TeamHeadId,
                AssignedAt = now,
                UnassignedAt = null,
                Remarks = remarks
            };

            await _assignmentRepository.AddAsync(assignment);

            // 14. Change status for first-time assignment.
            if (!isReassignment)
            {
                var previousStatus = ticket.Status;

                ticket.Status = "Assigned";
                ticket.UpdatedAt = now;

                _ticketRepository.Update(ticket);

                var history = new TicketHistory
                {
                    TicketId = ticket.TicketId,
                    PreviousStatus = previousStatus,
                    NewStatus = "Assigned",
                    ChangedByUserId = teamHeadUserId,
                    Remarks = "Ticket assigned to a technician by the Team Head.",
                    ChangedAt = now
                };

                await _historyRepository.AddAsync(history);
            }

            // 15. Notify newly assigned technician.
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = technician.UserId,
                TicketId = ticketId,
                Title = isReassignment
                    ? "Ticket Reassigned to You"
                    : "New Ticket Assigned",
                Message =
                    $"Ticket {ticket.TicketNumber} has been assigned to you.",
                NotificationType = "TicketAssignment",
                IsRead = false,
                CreatedAt = now
            });

            // 16. Notify old technician after reassignment.
            if (previousTechnicianUser != null)
            {
                await _notificationRepository.AddAsync(new Notification
                {
                    UserId = previousTechnicianUser.Id,
                    TicketId = ticketId,
                    Title = "Ticket Reassigned",
                    Message =
                        $"Ticket {ticket.TicketNumber} has been reassigned to another technician.",
                    NotificationType = "TicketReassignment",
                    IsRead = false,
                    CreatedAt = now
                });
            }

            // 17. Notify customer.
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = complaint.Customer.UserId,
                TicketId = ticketId,
                Title = "Technician Assigned",
                Message =
                    $"A technician has been assigned to your ticket {ticket.TicketNumber}.",
                NotificationType = "TicketAssignment",
                IsRead = false,
                CreatedAt = now
            });

            // 18. Save pending changes.
            // All repositories must share the same scoped ApplicationDbContext.
            await _assignmentRepository.SaveChangesAsync();

            // 19. Return assignment response.
            return new TicketAssignmentResponseDto
            {
                TicketAssignmentId = assignment.TicketAssignmentId,
                TechnicianId = technician.TechnicianId,
                TechnicianName = technicianUser.FullName,
                AssignedByTeamHeadId = teamHead.TeamHeadId,
                TeamHeadName = teamHeadUser.FullName,
                AssignedAt = assignment.AssignedAt,
                UnassignedAt = assignment.UnassignedAt,
                Remarks = assignment.Remarks
            };
        }

        // Retrieve assignment history for a ticket.
        public async Task<IEnumerable<TicketAssignmentResponseDto>>
            GetTicketAssignmentsAsync(
                int ticketId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead,
                bool isTechnician)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);

            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            await EnsureTicketAssignmentHistoryAccessAsync(
                ticket,
                requesterUserId,
                isAdmin,
                isTeamHead,
                isTechnician);

            var assignments = await _assignmentRepository
                .GetTicketAssignmentsAsync(ticketId);

            return assignments.Select(MapAssignmentToDto);
        }

        // Retrieve assignment history for a technician.
        public async Task<IEnumerable<TicketAssignmentResponseDto>>
            GetTechnicianAssignmentsAsync(
                int technicianId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead,
                bool isTechnician)
        {
            var technician = await _technicianRepository
                .GetTechnicianWithDetailsAsync(technicianId);

            if (technician == null)
            {
                throw new KeyNotFoundException("Technician not found.");
            }

            if (!isAdmin)
            {
                if (isTeamHead)
                {
                    var teamHead = await _teamHeadRepository
                        .GetByUserIdAsync(requesterUserId);

                    if (teamHead?.TeamId != technician.TeamId)
                    {
                        throw new UnauthorizedAccessException(
                            "You cannot view assignment history for technicians outside your team.");
                    }
                }
                else if (isTechnician)
                {
                    var requester = await _technicianRepository
                        .GetByUserIdAsync(requesterUserId);

                    if (requester?.TechnicianId != technicianId)
                    {
                        throw new UnauthorizedAccessException(
                            "You can only view your own assignment history.");
                    }
                }
                else
                {
                    throw new UnauthorizedAccessException(
                        "You are not authorized to view technician assignment history.");
                }
            }

            var assignments = await _assignmentRepository
                .GetTechnicianAssignmentsAsync(technicianId);

            return assignments.Select(MapAssignmentToDto);
        }

        private async Task EnsureTicketAssignmentHistoryAccessAsync(
            Ticket ticket,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician)
        {
            if (isAdmin)
                return;

            if (isTeamHead)
            {
                var teamHead = await _teamHeadRepository
                    .GetByUserIdAsync(requesterUserId);

                if (teamHead?.TeamId == ticket.TeamId)
                    return;
            }
            else if (isTechnician)
            {
                var technician = await _technicianRepository
                    .GetByUserIdAsync(requesterUserId);

                if (technician != null)
                {
                    var activeAssignment = await _assignmentRepository
                        .GetActiveAssignmentAsync(ticket.TicketId);

                    if (activeAssignment?.TechnicianId == technician.TechnicianId)
                        return;
                }
            }

            throw new UnauthorizedAccessException(
                "You are not authorized to view assignment history for this ticket.");
        }

        private static TicketAssignmentResponseDto MapAssignmentToDto(
            TicketAssignment assignment)
        {
            return new TicketAssignmentResponseDto
            {
                TicketAssignmentId = assignment.TicketAssignmentId,
                TechnicianId = assignment.TechnicianId,
                TechnicianName =
                    assignment.Technician?.User?.FullName ?? string.Empty,
                AssignedByTeamHeadId = assignment.AssignedByTeamHeadId,
                TeamHeadName =
                    assignment.AssignedByTeamHead?.User?.FullName
                    ?? string.Empty,
                AssignedAt = assignment.AssignedAt,
                UnassignedAt = assignment.UnassignedAt,
                Remarks = assignment.Remarks
            };
        }
    }
}
