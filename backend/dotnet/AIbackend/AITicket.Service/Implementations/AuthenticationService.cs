
using AITicket.Data.Context;
using AITicket.Models.DTOs.Auth;
using AITicket.Models.Entities;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AITicket.Service.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            IConfiguration configuration,
            IEmailService emailService,
            SignInManager<User> signInManager,
            ILogger<AuthenticationService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
            _signInManager = signInManager;
            _logger = logger;
        }

        // CUSTOMER REGISTRATION
        public async Task<AuthResponseDto> RegisterCustomerAsync(
            RegisterCustomerDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null)
                throw new InvalidOperationException(
                    "An account with this email already exists.");

            const string roleName = "Customer";

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FullName = dto.FullName,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(
                user, dto.Password);

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));

            try
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user, roleName);

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));

                var customer = new Customer
                {
                    UserId = user.Id,
                    CompanyName = dto.CompanyName,
                    Department = dto.Department
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                return await GenerateAuthResponseAsync(user);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }
        }

        // LOGIN
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            var signInResult = await _signInManager.CheckPasswordSignInAsync(
                user,
                dto.Password,
                lockoutOnFailure: true);

            if (!signInResult.Succeeded)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            return await GenerateAuthResponseAsync(user);
        }

        // REFRESH ACCESS TOKEN
        public async Task<AuthResponseDto> RefreshTokenAsync(
            RefreshTokenDto dto)
        {
            var tokenHash = HashToken(dto.RefreshToken);
            var now = DateTime.UtcNow;

            var storedToken = await _context.RefreshTokens
                .AsNoTracking()
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

            if (storedToken == null ||
                storedToken.IsRevoked ||
                storedToken.ExpiresAt <= now ||
                !storedToken.User.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var tokenRevoked = await _context.RefreshTokens
                .Where(rt => rt.RefreshTokenId == storedToken.RefreshTokenId &&
                             rt.RevokedAt == null &&
                             rt.ExpiresAt > now)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(rt => rt.RevokedAt, now));

            if (tokenRevoked != 1)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            var response = await GenerateAuthResponseAsync(storedToken.User);
            await transaction.CommitAsync();

            return response;
        }

        // LOGOUT
        public async Task LogoutAsync(
            string userId,
            RefreshTokenDto dto)
        {
            var tokenHash = HashToken(dto.RefreshToken);

            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt =>
                    rt.TokenHash == tokenHash &&
                    rt.UserId == userId);

            if (storedToken != null && !storedToken.IsRevoked)
            {
                storedToken.RevokedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        // CHANGE PASSWORD
        public async Task ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword);

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));

            // Revoke all existing refresh tokens after password change.
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
                .ToListAsync();

            foreach (var token in tokens)
                token.RevokedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // FORGOT PASSWORD
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            // Do not reveal whether the email exists.
            if (user == null || !user.IsActive)
                return;

            try
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var frontendUrl = _configuration[
                    "PasswordReset:FrontendUrl"];

                if (string.IsNullOrWhiteSpace(frontendUrl))
                    throw new InvalidOperationException(
                        "Password reset frontend URL is not configured.");

                var resetUrl =
                    $"{frontendUrl}?email={Uri.EscapeDataString(user.Email!)}" +
                    $"&token={Uri.EscapeDataString(token)}";

                var body = $@"
                    <h2>AI Customer Support</h2>
                    <p>Hello {WebUtility.HtmlEncode(user.FullName)},</p>
                    <p>We received a request to reset your password.</p>
                    <p>
                        <a href=""{resetUrl}"">Reset Your Password</a>
                    </p>
                    <p>If you did not request this, please ignore this email.</p>
                ";

                await _emailService.SendEmailAsync(
                    user.Email!,
                    "AI Customer Support - Password Reset",
                    body);
            }
            catch (Exception exception) when (
                exception is SmtpException or InvalidOperationException)
            {
                _logger.LogError(
                    exception,
                    "Could not deliver a password reset email.");
            }
        }

        // RESET PASSWORD
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null || !user.IsActive)
                throw new InvalidOperationException(
                    "Invalid password reset request.");

            var result = await _userManager.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword);

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));

            // Revoke all existing refresh tokens.
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == user.Id && rt.RevokedAt == null)
                .ToListAsync();

            foreach (var token in tokens)
                token.RevokedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // GENERATE ACCESS TOKEN AND REFRESH TOKEN
        private async Task<AuthResponseDto> GenerateAuthResponseAsync(
            User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var role = roles.FirstOrDefault() ?? string.Empty;

            var expirationMinutes =
                _configuration.GetValue<int>(
                    "Jwt:AccessTokenExpirationMinutes");

            var refreshExpirationDays =
                _configuration.GetValue<int>(
                    "Jwt:RefreshTokenExpirationDays");

            if (expirationMinutes <= 0 || refreshExpirationDays <= 0)
                throw new InvalidOperationException(
                    "JWT expiration settings are invalid.");

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var secretKey = _configuration["Jwt:SecretKey"];

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) ||
                string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException(
                    "JWT configuration is incomplete.");
            }

            byte[] keyBytes;

            try
            {
                keyBytes = Convert.FromBase64String(secretKey);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException(
                    "JWT SecretKey must be a valid Base64 string.");
            }

            if (keyBytes.Length < 32)
                throw new InvalidOperationException(
                    "JWT SecretKey must contain at least 32 bytes.");

            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var accessTokenExpiry = now.AddMinutes(expirationMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            foreach (var userRole in roles)
                claims.Add(new Claim(ClaimTypes.Role, userRole));

            var jwtToken = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: accessTokenExpiry,
                signingCredentials: credentials);

            var accessToken = new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);

            var refreshTokenValue = GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = HashToken(refreshTokenValue),
                CreatedAt = now,
                ExpiresAt = now.AddDays(refreshExpirationDays)
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = role,
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                AccessTokenExpiresAt = accessTokenExpiry
            };
        }

        // GENERATE CRYPTOGRAPHICALLY SECURE REFRESH TOKEN
        private static string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        // HASH REFRESH TOKEN BEFORE DATABASE STORAGE
        private static string HashToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);

            var hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
