using AITicket.Models.DTOs.TeamHead;
using AITicket.Models.DTOs.User;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AITicket.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly ITeamHeadService _teamHeadService;
        private readonly ITechnicianService _technicianService;

        public UserService(
            IUserRepository userRepository,
            UserManager<User> userManager,
            ITeamHeadService teamHeadService,
            ITechnicianService technicianService)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _teamHeadService = teamHeadService;
            _technicianService = technicianService;
        }

        public async Task<UserResponseDto> CreateStaffUserAsync(
            CreateStaffDto dto)
        {
            var role = dto.Role?.Trim();

            if (role != "TeamHead" && role != "Technician")
                throw new ArgumentException(
                    "Role must be either TeamHead or Technician.");

            if (!dto.TeamId.HasValue || dto.TeamId.Value <= 0)
                throw new ArgumentException(
                    "A valid TeamId is required.");

            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                throw new InvalidOperationException(
                    "An account with this email already exists.");

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true,
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(
                user, dto.Password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        createResult.Errors.Select(e => e.Description)));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }

            try
            {
                if (role == "TeamHead")
                {
                    await _teamHeadService.CreateTeamHeadAsync(
                        new CreateTeamHeadDto
                        {
                            UserId = user.Id,
                            TeamId = dto.TeamId.Value
                        });
                }
                else
                {
                    await _technicianService.CreateTechnicianAsync(
                        user.Id,
                        dto.TeamId.Value,
                        dto.Specialization);
                }
            }
            catch
            {
                // Remove the newly created account if profile creation fails.
                await _userManager.DeleteAsync(user);
                throw;
            }

            return await MapToDtoAsync(user);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            return user == null ? null : await MapToDtoAsync(user);
        }

        public async Task<UserResponseDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            return user == null ? null : await MapToDtoAsync(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userDtos = new List<UserResponseDto>();

            foreach (var user in users)
                userDtos.Add(await MapToDtoAsync(user));

            return userDtos;
        }

        public async Task<IEnumerable<UserResponseDto>> GetActiveUsersAsync()
        {
            var users = await _userRepository.GetActiveUsersAsync();
            var userDtos = new List<UserResponseDto>();

            foreach (var user in users)
                userDtos.Add(await MapToDtoAsync(user));

            return userDtos;
        }

        public async Task<UserResponseDto?> UpdateUserAsync(
            string userId,
            UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return null;

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return await MapToDtoAsync(user);
        }

        public async Task<bool> UpdateUserStatusAsync(
            string userId,
            UpdateUserStatusDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return false;

            user.IsActive = dto.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        private async Task<UserResponseDto> MapToDtoAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new UserResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Role = roles.FirstOrDefault() ?? string.Empty,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }
}