using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Content.Server.Database.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class EditNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "has_been_edited",
                table: "server_news_entries",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_edited_at",
                table: "server_news_entries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "last_edited_by_id",
                table: "server_news_entries",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_server_news_entries_last_edited_by_id",
                table: "server_news_entries",
                column: "last_edited_by_id");

            migrationBuilder.AddForeignKey(
                name: "FK_server_news_entries_player_last_edited_by_id",
                table: "server_news_entries",
                column: "last_edited_by_id",
                principalTable: "player",
                principalColumn: "user_id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_server_news_entries_player_last_edited_by_id",
                table: "server_news_entries");

            migrationBuilder.DropIndex(
                name: "IX_server_news_entries_last_edited_by_id",
                table: "server_news_entries");

            migrationBuilder.DropColumn(
                name: "has_been_edited",
                table: "server_news_entries");

            migrationBuilder.DropColumn(
                name: "last_edited_at",
                table: "server_news_entries");

            migrationBuilder.DropColumn(
                name: "last_edited_by_id",
                table: "server_news_entries");
        }
    }
}
