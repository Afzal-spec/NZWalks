using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingdataforDifficuultiesandRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("cdf4a43f-b3f4-4f3a-a81d-81a86cec2ac2"), "Hard" },
                    { new Guid("de9fa70d-6ebb-4939-b090-2fecf66778e9"), "Easy" },
                    { new Guid("e5882d88-25a0-4626-9f8e-30efc36cd179"), "Medium" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("0749e22f-8c81-4c8b-b872-9d7591596aa4"), "AKL", "Auckland", "https://example.com/images/auckland.jpg" },
                    { new Guid("1849f33f-9d92-4d9c-b982-1a8791597bb5"), "WLG", "Wellington", "https://example.com/images/wellington.jpg" },
                    { new Guid("2950a44a-0e03-4e0a-b093-2b9902698cc6"), "CHC", "Christchurch", "https://example.com/images/christchurch.jpg" },
                    { new Guid("3061b55b-1f14-4f1b-c104-3caa92719dd7"), "DUD", "Dunedin", "https://example.com/images/dunedin.jpg" },
                    { new Guid("4172c66c-2f25-4f2c-d215-4dbb0382aee8"), "HMT", "Hamilton", "https://example.com/images/hamilton.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("cdf4a43f-b3f4-4f3a-a81d-81a86cec2ac2"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("de9fa70d-6ebb-4939-b090-2fecf66778e9"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("e5882d88-25a0-4626-9f8e-30efc36cd179"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("0749e22f-8c81-4c8b-b872-9d7591596aa4"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("1849f33f-9d92-4d9c-b982-1a8791597bb5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("2950a44a-0e03-4e0a-b093-2b9902698cc6"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("3061b55b-1f14-4f1b-c104-3caa92719dd7"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("4172c66c-2f25-4f2c-d215-4dbb0382aee8"));
        }
    }
}
