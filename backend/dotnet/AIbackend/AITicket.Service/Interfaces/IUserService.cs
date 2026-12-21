using AITicket.Models.DTOs.User;

namespace AITicket.Service.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto?> GetUserByIdAsync(string userId);

        Task<UserResponseDto?> GetUserByEmailAsync(string email);

        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();

        Task<IEnumerable<UserResponseDto>> GetActiveUsersAsync();

        Task<UserResponseDto?> UpdateUserAsync(
            string userId,
            UpdateUserDto dto);

        Task<bool> UpdateUserStatusAsync(
            string userId,
            UpdateUserStatusDto dto);

        Task<UserResponseDto> CreateStaffUserAsync(
            CreateStaffDto dto);
    }
}