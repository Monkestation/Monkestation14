using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.Server.Database.Migrations.Sqlite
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
                    monkestation_token_purchases_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    user_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    token_type = table.Column<string>(type: "TEXT", nullable: false),
                    purchase_round = table.Column<int>(type: "INTEGER", nullable: false),
                    granting_admin = table.Column<Guid>(type: "TEXT", nullable: true),
                    used_round = table.Column<int>(type: "INTEGER", nullable: true),
                    using_admin = table.Column<Guid>(type: "TEXT", nullable: true)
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
