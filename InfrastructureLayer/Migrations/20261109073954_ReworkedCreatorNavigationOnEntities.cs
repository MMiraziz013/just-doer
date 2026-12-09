using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class ReworkedCreatorNavigationOnEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_items_users_AuthorId",
                table: "task_items");

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "task_items");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "card_items");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "task_items",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "card_items",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_groups_CreatorId",
                table: "groups",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_card_items_CreatorId",
                table: "card_items",
                column: "CreatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_card_items_users_CreatorId",
                table: "card_items",
                column: "CreatorId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_groups_users_CreatorId",
                table: "groups",
                column: "CreatorId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_task_items_users_AuthorId",
                table: "task_items",
                column: "AuthorId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_card_items_users_CreatorId",
                table: "card_items");

            migrationBuilder.DropForeignKey(
                name: "FK_groups_users_CreatorId",
                table: "groups");

            migrationBuilder.DropForeignKey(
                name: "FK_task_items_users_AuthorId",
                table: "task_items");

            migrationBuilder.DropIndex(
                name: "IX_groups_CreatorId",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_card_items_CreatorId",
                table: "card_items");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "card_items");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "task_items",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "created_by",
                table: "task_items",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "groups",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "created_by",
                table: "card_items",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_task_items_users_AuthorId",
                table: "task_items",
                column: "AuthorId",
                principalTable: "users",
                principalColumn: "id");
        }
    }
}
