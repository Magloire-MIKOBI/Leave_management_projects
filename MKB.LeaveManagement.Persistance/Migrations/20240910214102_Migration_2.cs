using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MKB.LeaveManagement.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Migration_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2024, 9, 10, 23, 40, 59, 843, DateTimeKind.Local).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2024, 9, 10, 23, 40, 59, 843, DateTimeKind.Local).AddTicks(3368));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2024, 9, 1, 0, 52, 53, 670, DateTimeKind.Local).AddTicks(2039));

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2024, 9, 1, 0, 52, 53, 670, DateTimeKind.Local).AddTicks(2114));
        }
    }
}
