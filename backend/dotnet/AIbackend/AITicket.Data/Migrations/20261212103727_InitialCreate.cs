using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AITicket.Data.Migrations;

/// <inheritdoc />
public partial class _20261212103727_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProductCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Version = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductId);
            });

        migrationBuilder.CreateTable(
            name: "Teams",
            columns: table => new
            {
                TeamId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TeamName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Teams", x => x.TeamId);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                AuditLogId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EntityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.AuditLogId);
                table.ForeignKey(
                    name: "FK_AuditLogs_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CustomerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.CustomerId);
                table.ForeignKey(
                    name: "FK_Customers_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TeamHeads",
            columns: table => new
            {
                TeamHeadId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TeamId = table.Column<int>(type: "int", nullable: false),
                AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TeamHeads", x => x.TeamHeadId);
                table.ForeignKey(
                    name: "FK_TeamHeads_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TeamHeads_Teams_TeamId",
                    column: x => x.TeamId,
                    principalTable: "Teams",
                    principalColumn: "TeamId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Technicians",
            columns: table => new
            {
                TechnicianId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TeamId = table.Column<int>(type: "int", nullable: false),
                Specialization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Technicians", x => x.TechnicianId);
                table.ForeignKey(
                    name: "FK_Technicians_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Technicians_Teams_TeamId",
                    column: x => x.TeamId,
                    principalTable: "Teams",
                    principalColumn: "TeamId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Complaints",
            columns: table => new
            {
                ComplaintId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ModuleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsProcessed = table.Column<bool>(type: "bit", nullable: false),
                ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Complaints", x => x.ComplaintId);
                table.ForeignKey(
                    name: "FK_Complaints_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "CustomerId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Complaints_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ComplaintAttachments",
            columns: table => new
            {
                AttachmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ComplaintId = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FileSize = table.Column<long>(type: "bigint", nullable: false),
                UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComplaintAttachments", x => x.AttachmentId);
                table.ForeignKey(
                    name: "FK_ComplaintAttachments_Complaints_ComplaintId",
                    column: x => x.ComplaintId,
                    principalTable: "Complaints",
                    principalColumn: "ComplaintId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ComplaintSummaries",
            columns: table => new
            {
                ComplaintSummaryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ComplaintId = table.Column<int>(type: "int", nullable: false),
                IssueSummary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RootCause = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SuggestedSolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Priority = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComplaintSummaries", x => x.ComplaintSummaryId);
                table.ForeignKey(
                    name: "FK_ComplaintSummaries_Complaints_ComplaintId",
                    column: x => x.ComplaintId,
                    principalTable: "Complaints",
                    principalColumn: "ComplaintId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                TicketId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ComplaintId = table.Column<int>(type: "int", nullable: false),
                TicketNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.TicketId);
                table.ForeignKey(
                    name: "FK_Tickets_Complaints_ComplaintId",
                    column: x => x.ComplaintId,
                    principalTable: "Complaints",
                    principalColumn: "ComplaintId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VoiceCalls",
            columns: table => new
            {
                VoiceCallId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ComplaintId = table.Column<int>(type: "int", nullable: false),
                CallProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProviderCallId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CallStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                RecordingUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VoiceCalls", x => x.VoiceCallId);
                table.ForeignKey(
                    name: "FK_VoiceCalls_Complaints_ComplaintId",
                    column: x => x.ComplaintId,
                    principalTable: "Complaints",
                    principalColumn: "ComplaintId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                NotificationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TicketId = table.Column<int>(type: "int", nullable: true),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NotificationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                table.ForeignKey(
                    name: "FK_Notifications_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Notifications_Tickets_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Tickets",
                    principalColumn: "TicketId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SolutionReviews",
            columns: table => new
            {
                SolutionReviewId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketId = table.Column<int>(type: "int", nullable: false),
                ReviewedByTeamHeadId = table.Column<int>(type: "int", nullable: false),
                SolutionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReviewStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReviewRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SolutionReviews", x => x.SolutionReviewId);
                table.ForeignKey(
                    name: "FK_SolutionReviews_TeamHeads_ReviewedByTeamHeadId",
                    column: x => x.ReviewedByTeamHeadId,
                    principalTable: "TeamHeads",
                    principalColumn: "TeamHeadId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SolutionReviews_Tickets_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Tickets",
                    principalColumn: "TicketId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TicketAssignments",
            columns: table => new
            {
                TicketAssignmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketId = table.Column<int>(type: "int", nullable: false),
                TechnicianId = table.Column<int>(type: "int", nullable: false),
                AssignedByTeamHeadId = table.Column<int>(type: "int", nullable: false),
                AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UnassignedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketAssignments", x => x.TicketAssignmentId);
                table.ForeignKey(
                    name: "FK_TicketAssignments_TeamHeads_AssignedByTeamHeadId",
                    column: x => x.AssignedByTeamHeadId,
                    principalTable: "TeamHeads",
                    principalColumn: "TeamHeadId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TicketAssignments_Technicians_TechnicianId",
                    column: x => x.TechnicianId,
                    principalTable: "Technicians",
                    principalColumn: "TechnicianId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TicketAssignments_Tickets_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Tickets",
                    principalColumn: "TicketId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TicketHistories",
            columns: table => new
            {
                TicketHistoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketId = table.Column<int>(type: "int", nullable: false),
                PreviousStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NewStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ChangedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketHistories", x => x.TicketHistoryId);
                table.ForeignKey(
                    name: "FK_TicketHistories_AspNetUsers_ChangedByUserId",
                    column: x => x.ChangedByUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TicketHistories_Tickets_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Tickets",
                    principalColumn: "TicketId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ConversationMessages",
            columns: table => new
            {
                ConversationMessageId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VoiceCallId = table.Column<int>(type: "int", nullable: false),
                Speaker = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MessageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConversationMessages", x => x.ConversationMessageId);
                table.ForeignKey(
                    name: "FK_ConversationMessages_VoiceCalls_VoiceCallId",
                    column: x => x.VoiceCallId,
                    principalTable: "VoiceCalls",
                    principalColumn: "VoiceCallId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_UserId",
            table: "AuditLogs",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ComplaintAttachments_ComplaintId",
            table: "ComplaintAttachments",
            column: "ComplaintId");

        migrationBuilder.CreateIndex(
            name: "IX_Complaints_CustomerId",
            table: "Complaints",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Complaints_ProductId",
            table: "Complaints",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ComplaintSummaries_ComplaintId",
            table: "ComplaintSummaries",
            column: "ComplaintId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ConversationMessages_VoiceCallId",
            table: "ConversationMessages",
            column: "VoiceCallId");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_UserId",
            table: "Customers",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_TicketId",
            table: "Notifications",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserId",
            table: "Notifications",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_ProductCode",
            table: "Products",
            column: "ProductCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SolutionReviews_ReviewedByTeamHeadId",
            table: "SolutionReviews",
            column: "ReviewedByTeamHeadId");

        migrationBuilder.CreateIndex(
            name: "IX_SolutionReviews_TicketId",
            table: "SolutionReviews",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_TeamHeads_TeamId",
            table: "TeamHeads",
            column: "TeamId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TeamHeads_UserId",
            table: "TeamHeads",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Teams_TeamName",
            table: "Teams",
            column: "TeamName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Technicians_TeamId",
            table: "Technicians",
            column: "TeamId");

        migrationBuilder.CreateIndex(
            name: "IX_Technicians_UserId",
            table: "Technicians",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketAssignments_AssignedByTeamHeadId",
            table: "TicketAssignments",
            column: "AssignedByTeamHeadId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketAssignments_TechnicianId",
            table: "TicketAssignments",
            column: "TechnicianId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketAssignments_TicketId",
            table: "TicketAssignments",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketHistories_ChangedByUserId",
            table: "TicketHistories",
            column: "ChangedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketHistories_TicketId",
            table: "TicketHistories",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_ComplaintId",
            table: "Tickets",
            column: "ComplaintId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_TicketNumber",
            table: "Tickets",
            column: "TicketNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_VoiceCalls_ComplaintId",
            table: "VoiceCalls",
            column: "ComplaintId");

        migrationBuilder.CreateIndex(
            name: "IX_VoiceCalls_ProviderCallId",
            table: "VoiceCalls",
            column: "ProviderCallId",
            unique: true,
            filter: "[ProviderCallId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "AuditLogs");

        migrationBuilder.DropTable(
            name: "ComplaintAttachments");

        migrationBuilder.DropTable(
            name: "ComplaintSummaries");

        migrationBuilder.DropTable(
            name: "ConversationMessages");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "SolutionReviews");

        migrationBuilder.DropTable(
            name: "TicketAssignments");

        migrationBuilder.DropTable(
            name: "TicketHistories");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "VoiceCalls");

        migrationBuilder.DropTable(
            name: "TeamHeads");

        migrationBuilder.DropTable(
            name: "Technicians");

        migrationBuilder.DropTable(
            name: "Tickets");

        migrationBuilder.DropTable(
            name: "Teams");

        migrationBuilder.DropTable(
            name: "Complaints");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "AspNetUsers");
    }
}
