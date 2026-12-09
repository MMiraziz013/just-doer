using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedColumnNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_items_card_items_CardId",
                table: "task_items");

            migrationBuilder.RenameColumn(
                name: "Priority",
                table: "task_items",
                newName: "priority");

            migrationBuilder.RenameColumn(
                name: "Deadline",
                table: "task_items",
                newName: "deadline");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "task_items",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "LabelId",
                table: "task_items",
                newName: "label_id");

            migrationBuilder.RenameColumn(
                name: "IsCompleted",
                table: "task_items",
                newName: "is_completed");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "task_items",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "task_items",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CardId",
                table: "task_items",
                newName: "card_id");

            migrationBuilder.RenameColumn(
                name: "AssigneeId",
                table: "task_items",
                newName: "assignee_id");

            migrationBuilder.RenameIndex(
                name: "IX_task_items_CardId",
                table: "task_items",
                newName: "IX_task_items_card_id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "refresh_tokens",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsRevoked",
                table: "refresh_tokens",
                newName: "is_revoked");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "labels",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "labels",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "groups",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "groups",
                newName: "created_at");

            migrationBuilder.AddForeignKey(
                name: "FK_task_items_card_items_card_id",
                table: "task_items",
                column: "card_id",
                principalTable: "card_items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_items_card_items_card_id",
                table: "task_items");

            migrationBuilder.RenameColumn(
                name: "priority",
                table: "task_items",
                newName: "Priority");

            migrationBuilder.RenameColumn(
                name: "deadline",
                table: "task_items",
                newName: "Deadline");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "task_items",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "label_id",
                table: "task_items",
                newName: "LabelId");

            migrationBuilder.RenameColumn(
                name: "is_completed",
                table: "task_items",
                newName: "IsCompleted");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "task_items",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "task_items",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "card_id",
                table: "task_items",
                newName: "CardId");

            migrationBuilder.RenameColumn(
                name: "assignee_id",
                table: "task_items",
                newName: "AssigneeId");

            migrationBuilder.RenameIndex(
                name: "IX_task_items_card_id",
                table: "task_items",
                newName: "IX_task_items_CardId");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "refresh_tokens",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "is_revoked",
                table: "refresh_tokens",
                newName: "IsRevoked");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "labels",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "labels",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "groups",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "groups",
                newName: "CreatedAt");

            migrationBuilder.AddForeignKey(
                name: "FK_task_items_card_items_CardId",
                table: "task_items",
                column: "CardId",
                principalTable: "card_items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
