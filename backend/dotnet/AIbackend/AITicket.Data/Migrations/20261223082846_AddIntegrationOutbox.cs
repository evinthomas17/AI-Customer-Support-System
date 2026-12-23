using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AITicket.Data.Migrations;

/// <inheritdoc />
public partial class _20261223082846_AddIntegrationOutbox : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "IntegrationOutbox",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExternalEventId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RetryCount = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                NextAttemptAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastError = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IntegrationOutbox", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_IntegrationOutbox_ExternalEventId",
            table: "IntegrationOutbox",
            column: "ExternalEventId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "IntegrationOutbox");
    }
}
