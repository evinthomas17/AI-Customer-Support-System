using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AITicket.Data.Migrations;

/// <inheritdoc />
public partial class _20261217105914_AddRefreshToken : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SolutionReviews_Technicians_TechnicianId",
            table: "SolutionReviews");

        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            columns: table => new
            {
                RefreshTokenId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TokenHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RefreshTokens", x => x.RefreshTokenId);
                table.ForeignKey(
                    name: "FK_RefreshTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_UserId",
            table: "RefreshTokens",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_SolutionReviews_Technicians_TechnicianId",
            table: "SolutionReviews",
            column: "TechnicianId",
            principalTable: "Technicians",
            principalColumn: "TechnicianId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SolutionReviews_Technicians_TechnicianId",
            table: "SolutionReviews");

        migrationBuilder.DropTable(
            name: "RefreshTokens");

        migrationBuilder.AddForeignKey(
            name: "FK_SolutionReviews_Technicians_TechnicianId",
            table: "SolutionReviews",
            column: "TechnicianId",
            principalTable: "Technicians",
            principalColumn: "TechnicianId",
            onDelete: ReferentialAction.Cascade);
    }
}
