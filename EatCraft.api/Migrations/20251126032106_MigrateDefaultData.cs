using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatCraft.api.Migrations
{
    /// <inheritdoc />
    public partial class MigrateDefaultData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "tbl_user",
                columns: new[] { "id", "email", "expired", "is_used", "name", "otp", "password", "role" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), "admin1@gmail.com", null, false, "admin", null, "admin123", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tbl_user",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));
        }
    }
}
