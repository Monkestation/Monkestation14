using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Content.Server.Database.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class monkestation_add_ticket_purchases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "monkestation_token_purchases",
                columns: table => new
                {
                    monkestation_token_purchases_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_type = table.Column<string>(type: "text", nullable: false),
                    purchase_round = table.Column<int>(type: "integer", nullable: false),
                    granting_admin = table.Column<Guid>(type: "uuid", nullable: true),
                    used_round = table.Column<int>(type: "integer", nullable: true),
                    using_admin = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_monkestation_token_purchases", x => x.monkestation_token_purchases_id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_monkestation_token_purchases_user_id",
                table: "monkestation_token_purchases",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_monkestation_token_purchases_user_id_token_type_used_round",
                table: "monkestation_token_purchases",
                columns: new[] { "user_id", "token_type", "used_round" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "monkestation_token_purchases");
        }
    }
}
