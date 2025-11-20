using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 20, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2982), "This is a demo task. Feel free to edit or delete it!", new DateTime(2025, 11, 23, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2980), 1, 0, "Welcome to Task Manager", null },
                    { 2, new DateTime(2025, 11, 20, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2989), "Write comprehensive documentation for the project", new DateTime(2025, 11, 27, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2987), 2, 1, "Complete project documentation", null },
                    { 3, new DateTime(2025, 11, 20, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2995), "Review pull requests from team members", new DateTime(2025, 11, 21, 14, 20, 34, 882, DateTimeKind.Local).AddTicks(2993), 2, 0, "Review code changes", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
