using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class PrototypeBoard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_labels_task_items_TaskItemId",
                table: "labels");

            migrationBuilder.DropIndex(
                name: "IX_labels_TaskItemId",
                table: "labels");

            migrationBuilder.DropColumn(
                name: "assignee_id",
                table: "task_items");

            migrationBuilder.DropColumn(
                name: "label_id",
                table: "task_items");

            migrationBuilder.DropColumn(
                name: "TaskItemId",
                table: "labels");

            migrationBuilder.AddColumn<int>(
                name: "position",
                table: "groups",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "position",
                table: "card_items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "task_item_labels",
                columns: table => new
                {
                    LabelsId = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskItemsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task_item_labels", x => new { x.LabelsId, x.TaskItemsId });
                    table.ForeignKey(
                        name: "FK_task_item_labels_labels_LabelsId",
                        column: x => x.LabelsId,
                        principalTable: "labels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_task_item_labels_task_items_TaskItemsId",
                        column: x => x.TaskItemsId,
                        principalTable: "task_items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_task_item_labels_TaskItemsId",
                table: "task_item_labels",
                column: "TaskItemsId");

            // Give existing columns and cards a starting order (by creation time)
            migrationBuilder.Sql("""
                UPDATE groups g SET position = s.rn
                FROM (SELECT "Id", ROW_NUMBER() OVER (ORDER BY created_at) - 1 AS rn FROM groups) s
                WHERE g."Id" = s."Id";
                """);

            migrationBuilder.Sql("""
                UPDATE card_items c SET position = s.rn
                FROM (SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "GroupId" ORDER BY created_at) - 1 AS rn FROM card_items) s
                WHERE c."Id" = s."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "task_item_labels");

            migrationBuilder.DropColumn(
                name: "position",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "position",
                table: "card_items");

            migrationBuilder.AddColumn<Guid>(
                name: "assignee_id",
                table: "task_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "label_id",
                table: "task_items",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TaskItemId",
                table: "labels",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_labels_TaskItemId",
                table: "labels",
                column: "TaskItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_labels_task_items_TaskItemId",
                table: "labels",
                column: "TaskItemId",
                principalTable: "task_items",
                principalColumn: "Id");
        }
    }
}
