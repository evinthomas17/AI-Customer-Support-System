using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AITicket.Data.Migrations;

/// <inheritdoc />
public partial class _20261217071939_AddRemarksToTicketAssignment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Remarks",
            table: "TicketAssignments",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Remarks",
            table: "TicketAssignments");
    }
}
