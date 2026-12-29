using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinanceBot.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229020251_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SpreadsheetBindings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                SpreadsheetId = table.Column<string>(type: "text", nullable: false),
                SheetName = table.Column<string>(type: "text", nullable: false),
                VerificationCode = table.Column<string>(type: "text", nullable: false),
                VerifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpreadsheetBindings", x => x.Id);
                table.ForeignKey(
                    name: "FK_SpreadsheetBindings_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WahaSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WahaSessions", x => x.Id);
                table.UniqueConstraint("AK_WahaSessions_Id_AccountId", x => new { x.Id, x.AccountId });
                table.ForeignKey(
                    name: "FK_WahaSessions_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TransactionEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                WahaMessageId = table.Column<string>(type: "text", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: true),
                OcurredOn = table.Column<DateOnly>(type: "date", nullable: false),
                SyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TransactionEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_TransactionEntries_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TransactionEntries_WahaSessions_SessionId_AccountId",
                    columns: x => new { x.SessionId, x.AccountId },
                    principalTable: "WahaSessions",
                    principalColumns: new[] { "Id", "AccountId" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WebhookAuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                WahaMessageId = table.Column<string>(type: "text", nullable: false),
                Payload = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                Error = table.Column<string>(type: "text", nullable: true),
                ReceivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WebhookAuditLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_WebhookAuditLogs_WahaSessions_SessionId",
                    column: x => x.SessionId,
                    principalTable: "WahaSessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SpreadsheetBindings_AccountId",
            table: "SpreadsheetBindings",
            column: "AccountId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SpreadsheetBindings_Id",
            table: "SpreadsheetBindings",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SpreadsheetBindings_SpreadsheetId",
            table: "SpreadsheetBindings",
            column: "SpreadsheetId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TransactionEntries_AccountId",
            table: "TransactionEntries",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_TransactionEntries_SessionId_AccountId",
            table: "TransactionEntries",
            columns: new[] { "SessionId", "AccountId" });

        migrationBuilder.CreateIndex(
            name: "IX_TransactionEntries_SessionId_WahaMessageId",
            table: "TransactionEntries",
            columns: new[] { "SessionId", "WahaMessageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WahaSessions_AccountId",
            table: "WahaSessions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_WahaSessions_Name",
            table: "WahaSessions",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WahaSessions_PhoneNumber",
            table: "WahaSessions",
            column: "PhoneNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WebhookAuditLogs_SessionId_WahaMessageId",
            table: "WebhookAuditLogs",
            columns: new[] { "SessionId", "WahaMessageId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SpreadsheetBindings");

        migrationBuilder.DropTable(
            name: "TransactionEntries");

        migrationBuilder.DropTable(
            name: "WebhookAuditLogs");

        migrationBuilder.DropTable(
            name: "WahaSessions");

        migrationBuilder.DropTable(
            name: "Accounts");
    }
}
