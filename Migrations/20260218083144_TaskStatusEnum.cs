using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MzansiSkillsSeeker.Migrations
{
    /// <inheritdoc />
    public partial class TaskStatusEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_TaskPosted_TaskId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskApplications_TaskPosted_TaskId",
                table: "TaskApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskPosted_Departments_DepartmentId",
                table: "TaskPosted");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskPosted_Users_HireId",
                table: "TaskPosted");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TaskPosted",
                table: "TaskPosted");

            migrationBuilder.RenameTable(
                name: "TaskPosted",
                newName: "Tasks");

            migrationBuilder.RenameIndex(
                name: "IX_TaskPosted_HireId",
                table: "Tasks",
                newName: "IX_Tasks_HireId");

            migrationBuilder.RenameIndex(
                name: "IX_TaskPosted_DepartmentId",
                table: "Tasks",
                newName: "IX_Tasks_DepartmentId");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Tasks",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Tasks_TaskId",
                table: "Ratings",
                column: "TaskId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskApplications_Tasks_TaskId",
                table: "TaskApplications",
                column: "TaskId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Departments_DepartmentId",
                table: "Tasks",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Users_HireId",
                table: "Tasks",
                column: "HireId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Tasks_TaskId",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskApplications_Tasks_TaskId",
                table: "TaskApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Departments_DepartmentId",
                table: "Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Users_HireId",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "TaskPosted");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_HireId",
                table: "TaskPosted",
                newName: "IX_TaskPosted_HireId");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_DepartmentId",
                table: "TaskPosted",
                newName: "IX_TaskPosted_DepartmentId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TaskPosted",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TaskPosted",
                table: "TaskPosted",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_TaskPosted_TaskId",
                table: "Ratings",
                column: "TaskId",
                principalTable: "TaskPosted",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskApplications_TaskPosted_TaskId",
                table: "TaskApplications",
                column: "TaskId",
                principalTable: "TaskPosted",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskPosted_Departments_DepartmentId",
                table: "TaskPosted",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskPosted_Users_HireId",
                table: "TaskPosted",
                column: "HireId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
