using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ByWay.Repository.Migrations
{
    /// <inheritdoc />
    public partial class time : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old column
            migrationBuilder.DropColumn(
                name: "Time",
                table: "Contents");

            // Add the new column as int
            migrationBuilder.AddColumn<int>(
                name: "Time",
                table: "Contents",
                type: "int",
                nullable: false,
                defaultValue: 0); // default value to avoid nulls
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the int column
            migrationBuilder.DropColumn(
                name: "Time",
                table: "Contents");

            // Recreate the old TimeSpan column
            migrationBuilder.AddColumn<TimeSpan>(
                name: "Time",
                table: "Contents",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0)); // default value
        }
    }
}
