
using System.Security.Claims;

using AITicket.Models.DTOs.Auth;
using AITicket.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // ==========================================
        // CUSTOMER REGISTRATION
        // POST: api/Authentication/register
        // ==========================================

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCustomerDto dto)
        {
            try
            {
                var result =
                    await _authenticationService.RegisterCustomerAsync(dto);

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ==========================================
        // LOGIN
        // POST: api/Authentication/login
        // ==========================================

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            try
            {
                var result =
                    await _authenticationService.LoginAsync(dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }
        }

        // ==========================================
        // REFRESH TOKEN
        // POST: api/Authentication/refresh-token
        // ==========================================

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenDto dto)
        {
            try
            {
                var result =
                    await _authenticationService.RefreshTokenAsync(dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Invalid or expired refresh token."
                });
            }
        }

        // ==========================================
        // LOGOUT
        // POST: api/Authentication/logout
        // ==========================================

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            [FromBody] RefreshTokenDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            await _authenticationService.LogoutAsync(userId, dto);

            return Ok(new
            {
                message = "Logged out successfully."
            });
        }

        // ==========================================
        // CHANGE PASSWORD
        // PUT: api/Authentication/change-password
        // ==========================================

        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                await _authenticationService.ChangePasswordAsync(
                    userId, dto);

                return Ok(new
                {
                    message = "Password changed successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ==========================================
        // FORGOT PASSWORD
        // POST: api/Authentication/forgot-password
        // ==========================================

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordDto dto)
        {
            try
            {
                await _authenticationService.ForgotPasswordAsync(dto);

                return Ok(new
                {
                    message = "If an account exists with this email, " +
                              "a password reset link will be sent."
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "Unable to process the request."
                    });
            }
        }

        // ==========================================
        // RESET PASSWORD
        // POST: api/Authentication/reset-password
        // ==========================================

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDto dto)
        {
            try
            {
                await _authenticationService.ResetPasswordAsync(dto);

                return Ok(new
                {
                    message = "Password reset successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
