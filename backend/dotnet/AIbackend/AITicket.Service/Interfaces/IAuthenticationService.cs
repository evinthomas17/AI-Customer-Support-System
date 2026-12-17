using AITicket.Models.DTOs.Auth;

namespace AITicket.Service.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthResponseDto> RegisterCustomerAsync(
            RegisterCustomerDto dto);

        Task<AuthResponseDto> LoginAsync(
            LoginDto dto);

        Task<AuthResponseDto> RefreshTokenAsync(
            RefreshTokenDto dto);

        Task LogoutAsync(
            string userId,
            RefreshTokenDto dto);

        Task ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto);

        Task ForgotPasswordAsync(
            ForgotPasswordDto dto);

        Task ResetPasswordAsync(
            ResetPasswordDto dto);
    }
}