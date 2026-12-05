using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DejaDue.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205010647_AddPendingEmail : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "pending_email",
            table: "users",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "pending_email",
            table: "users");
    }
}
