
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Scalar.AspNetCore;

using AITicket.API.Filters;
using AITicket.API.Data;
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
builder.Services.AddScoped<IComplaintAttachmentRepository, ComplaintAttachmentRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITechnicianRepository, TechnicianRepository>();
builder.Services.AddScoped<ITicketAssignmentRepository, TicketAssignmentRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<ISolutionReviewRepository, SolutionReviewRepository>();
builder.Services.AddScoped<IVoiceCallRepository, VoiceCallRepository>();
builder.Services.AddScoped<ITeamHeadRepository, TeamHeadRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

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
builder.Services.AddScoped<ITechnicianService, TechnicianService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<ITeamHeadService, TeamHeadService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IComplaintAttachmentService, ComplaintAttachmentService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<AuditLogActionFilter>();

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

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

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

builder.Services.AddControllers(options =>
    options.Filters.AddService<AuditLogActionFilter>());

// ==========================================
// OpenAPI + JWT Bearer Configuration
// ==========================================

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var metadata =
            context.Description.ActionDescriptor.EndpointMetadata;

        var requiresAuthorization =
            metadata.OfType<IAuthorizeData>().Any();

        var allowsAnonymous =
            metadata.OfType<IAllowAnonymous>().Any();

        if (requiresAuthorization && !allowsAnonymous)
        {
            operation.Security ??=
                new List<OpenApiSecurityRequirement>();

            operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        context.Document
                    )] = new List<string>()
                }
            );
        }

        return Task.CompletedTask;
    });
});

// ==========================================
// Authorization Configuration
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// Django Integration HTTP Client Configuration
// ==========================================

void ConfigureDjangoHttpClient(IServiceProvider serviceProvider, HttpClient client)
{
    var configuration =
        serviceProvider.GetRequiredService<IConfiguration>();

    var baseUrl = configuration[
        "IntegrationSettings:DjangoBaseUrl"];

    var secret = configuration[
        "IntegrationSettings:DjangoSharedSecret"];

    if (string.IsNullOrWhiteSpace(baseUrl) ||
        string.IsNullOrWhiteSpace(secret))
    {
        throw new InvalidOperationException(
            "Django integration configuration is missing.");
    }

    if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var djangoUri) ||
        (djangoUri.Scheme != Uri.UriSchemeHttp &&
         djangoUri.Scheme != Uri.UriSchemeHttps))
    {
        throw new InvalidOperationException(
            "Django integration base URL is invalid.");
    }

    client.BaseAddress = djangoUri;

    client.DefaultRequestHeaders.Add(
        "X-Integration-Secret", secret);
}

builder.Services.AddHttpClient<IDjangoChatService, DjangoChatService>(
    ConfigureDjangoHttpClient);

builder.Services.AddHttpClient<IDjangoIntegrationService, DjangoIntegrationService>(
    ConfigureDjangoHttpClient);

builder.Services.AddHostedService<OutboxBackgroundService>();

// ==========================================
// Build Application
// ==========================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    Console.WriteLine("Starting Admin Seeder...");

    await AdminSeeder.CreateAdminAsync(
        app.Services,
        app.Configuration);

    Console.WriteLine("Admin Seeder Completed Successfully.");
}

// ==========================================
// OpenAPI and Scalar API Documentation
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

// ==========================================
// HTTP Request Pipeline
// ==========================================

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
