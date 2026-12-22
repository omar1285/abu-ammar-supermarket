using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AbuAmmar.Api.Migrations;

/// <inheritdoc />
public partial class _20261220003535_SeedInitialCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "IsActive", "Name" },
            values: new object[,]
            {
                { 1, true, "ألبان" },
                { 2, true, "عصائر ومشروبات" },
                { 3, true, "منظفات" },
                { 4, true, "معلبات" },
                { 5, true, "شيبسي ومقرمشات" },
                { 6, true, "حلويات" }
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "Barcode", "CategoryId", "CreatedAt", "IsActive", "LowStockThreshold", "Name", "PurchaseCost", "SellingPrice", "UpdatedAt" },
            values: new object[,]
            {
                { 1, "DEMO-0001", 1, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.000m, "لبن كامل الدسم 1 لتر", 32.0000m, 38.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 2, "DEMO-0002", 1, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 15.000m, "زبادي طبيعي 105 جم", 6.5000m, 8.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 3, "DEMO-0003", 1, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 8.000m, "جبنة بيضاء 250 جم", 22.0000m, 27.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 4, "DEMO-0004", 1, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 5.000m, "زبدة طبيعي 200 جم", 55.0000m, 65.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 5, "DEMO-0005", 2, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.000m, "عصير مانجو 1 لتر", 24.0000m, 30.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 6, "DEMO-0006", 2, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 20.000m, "عصير برتقال 200 مل", 7.0000m, 9.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 7, "DEMO-0007", 2, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.000m, "عصير تفاح 1 لتر", 23.5000m, 29.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 8, "DEMO-0008", 3, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 8.000m, "صابون مواعين 1 لتر", 28.0000m, 35.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 9, "DEMO-0009", 3, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 6.000m, "مسحوق غسيل 1 كجم", 62.0000m, 75.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 10, "DEMO-0010", 3, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 8.000m, "كلور منظف 1 لتر", 18.0000m, 23.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 11, "DEMO-0011", 4, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 12.000m, "فول مدمس 400 جم", 14.0000m, 18.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 12, "DEMO-0012", 4, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.000m, "تونة قطع 170 جم", 42.0000m, 52.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 13, "DEMO-0013", 4, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.000m, "صلصة طماطم 320 جم", 19.0000m, 24.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 14, "DEMO-0014", 4, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 8.000m, "ساردين معلب 125 جم", 26.0000m, 33.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 15, "DEMO-0015", 5, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 15.000m, "شيبسي بالملح عائلي", 11.5000m, 15.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 16, "DEMO-0016", 5, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 20.000m, "شيبسي بالجبنة متوسط", 7.5000m, 10.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 17, "DEMO-0017", 5, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 15.000m, "بسكويت مالح 100 جم", 9.0000m, 12.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 18, "DEMO-0018", 6, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 12.000m, "شوكولاتة بالحليب 45 جم", 16.0000m, 20.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 19, "DEMO-0019", 6, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 15.000m, "بسكويت بالشوكولاتة 80 جم", 10.0000m, 13.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { 20, "DEMO-0020", 6, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 20.000m, "كيك محشو بالفانيليا", 6.0000m, 8.00m, new DateTimeOffset(new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 17);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 18);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 19);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "Id",
            keyValue: 20);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 6);
    }
}
