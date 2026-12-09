using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeyForGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_groups_users_CreatorId",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_groups_CreatorId",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "groups");

            migrationBuilder.CreateIndex(
                name: "IX_groups_created_by",
                table: "groups",
                column: "created_by");

            migrationBuilder.AddForeignKey(
                name: "FK_groups_users_created_by",
                table: "groups",
                column: "created_by",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_groups_users_created_by",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_groups_created_by",
                table: "groups");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_groups_CreatorId",
                table: "groups",
                column: "CreatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_groups_users_CreatorId",
                table: "groups",
                column: "CreatorId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
