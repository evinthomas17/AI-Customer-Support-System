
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

        public UserService(
            IUserRepository userRepository,
            UserManager<User> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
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
            {
                return null;
            }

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
            {
                return false;
            }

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
