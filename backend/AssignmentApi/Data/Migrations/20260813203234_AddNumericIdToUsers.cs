using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNumericIdToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumericId",
                table: "Users",
                type: "integer",
                nullable: true);

            // Backfill existing users with role-based numeric IDs using CTE
            migrationBuilder.Sql(@"
                WITH numbered_users AS (
                    SELECT ""Id"", ""Role"", ROW_NUMBER() OVER (PARTITION BY ""Role"" ORDER BY ""CreatedAt"") as rn
                    FROM ""Users""
                )
                UPDATE ""Users"" u
                SET ""NumericId"" = CASE 
                    WHEN nw.""Role"" = 0 THEN 10000 + nw.rn
                    WHEN nw.""Role"" = 1 THEN 20000 + nw.rn
                    WHEN nw.""Role"" = 2 THEN 30000 + nw.rn
                END
                FROM numbered_users nw
                WHERE u.""Id"" = nw.""Id""
            ");

            migrationBuilder.AlterColumn<int>(
                name: "NumericId",
                table: "Users",
                type: "integer",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Users_NumericId",
                table: "Users",
                column: "NumericId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_NumericId",
                table: "Users");

            migrationBuilder.AlterColumn<int>(
                name: "NumericId",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.DropColumn(
                name: "NumericId",
                table: "Users");
        }
    }
}
