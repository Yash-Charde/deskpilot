using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Tickets.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketNumberAndCustomerName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "Tickets",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Number",
                table: "Tickets",
                type: "integer",
                nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Number",
                table: "Tickets",
                column: "Number",
                unique: true);

            migrationBuilder.Sql("""
                UPDATE "Tickets" AS t
                SET "CustomerName" = e."UserName"
                FROM "TicketEvents" AS e
                WHERE e."TicketId" = t."Id" AND e."UserId" = t."CustomerId";
                """);

            migrationBuilder.Sql("""
                UPDATE "Tickets" SET "CustomerName" = 'Unknown customer' WHERE "CustomerName" = '';
                """);

            migrationBuilder.Sql("""
                ALTER TABLE "Tickets" ALTER COLUMN "CustomerName" DROP DEFAULT;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tickets_Number",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "Tickets");
        }
    }
}
