
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using AITicket.Data.Context;
using AITicket.Models.Entities;

using AITicket.Repository.Interfaces;
using AITicket.Repository.Implementations;

using AITicket.Service.Interfaces;
using AITicket.Service.Implementations;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// Database Configuration
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==========================================
// Generic Repository Dependency Injection
// ==========================================

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>)
);

// ==========================================
// Specialized Repository Dependency Injection
// ==========================================

builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IComplaintRepository, ComplaintRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITechnicianRepository, TechnicianRepository>();
builder.Services.AddScoped<ITicketAssignmentRepository, TicketAssignmentRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<ISolutionReviewRepository, SolutionReviewRepository>();
builder.Services.AddScoped<IVoiceCallRepository, VoiceCallRepository>();
builder.Services.AddScoped<ITeamHeadRepository, TeamHeadRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ==========================================
// Service Dependency Injection
// ==========================================

builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<ITicketAssignmentService, TicketAssignmentService>();
builder.Services.AddScoped<ISolutionReviewService, SolutionReviewService>();
builder.Services.AddScoped<IVoiceCallService, VoiceCallService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// ==========================================
// ASP.NET Identity Configuration
// ==========================================

builder.Services.AddIdentityCore<User>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

// ==========================================
// JWT Authentication Configuration
// ==========================================

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"];

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience) ||
    string.IsNullOrWhiteSpace(jwtSecretKey))
{
    throw new InvalidOperationException(
        "JWT configuration is missing. Check Jwt settings."
    );
}

byte[] jwtKeyBytes;

try
{
    jwtKeyBytes = Convert.FromBase64String(jwtSecretKey);
}
catch (FormatException)
{
    throw new InvalidOperationException(
        "JWT SecretKey must be a valid Base64 string."
    );
}

if (jwtKeyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must contain at least 32 bytes."
    );
}

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(jwtKeyBytes),

                ClockSkew = TimeSpan.FromMinutes(1),

                NameClaimType =
                    System.Security.Claims.ClaimTypes.Name,

                RoleClaimType =
                    System.Security.Claims.ClaimTypes.Role
            };
    });

// ==========================================
// Controller Configuration
// ==========================================

builder.Services.AddControllers();

// ==========================================
// OpenAPI Configuration
// ==========================================

builder.Services.AddOpenApi();

// ==========================================
// Authorization Configuration
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// Build Application
// ==========================================

var app = builder.Build();

// ==========================================
// HTTP Request Pipeline
// ==========================================

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
app.UseHttpsRedirection();

// Authentication MUST run before Authorization
app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

// Run Application
app.Run();
