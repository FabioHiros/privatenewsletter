using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Newsletter.Persistence.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddSubscriberTrust : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsTrusted",
                table: "TelegramSubscribers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsTrusted",
                table: "TelegramSubscribers");
        }
    }
}
