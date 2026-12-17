using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AITicket.Data.Migrations;

/// <inheritdoc />
public partial class _20261217085205_AddTechnicianToSolutionReview : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "TechnicianId",
            table: "SolutionReviews",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_SolutionReviews_TechnicianId",
            table: "SolutionReviews",
            column: "TechnicianId");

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

        migrationBuilder.DropIndex(
            name: "IX_SolutionReviews_TechnicianId",
            table: "SolutionReviews");

        migrationBuilder.DropColumn(
            name: "TechnicianId",
            table: "SolutionReviews");
    }
}
