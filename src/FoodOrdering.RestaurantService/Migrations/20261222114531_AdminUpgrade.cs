using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodOrdering.RestaurantService.Migrations
{
    /// <inheritdoc />
    public partial class AdminUpgrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CostForTwo",
                table: "Restaurants",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Restaurants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Restaurants",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Restaurants",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "MenuItems",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBestseller",
                table: "MenuItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1789983665266-f1a6ea13b311?auto=format&fit=crop&w=640&q=75", true });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "IsBestseller" },
                values: new object[] { "Cottage cheese in a rich tomato gravy", "https://images.unsplash.com/photo-1631452180519-c014fe946bc7?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "IsBestseller" },
                values: new object[] { "Tandoori chicken in creamy makhani gravy", "https://images.unsplash.com/photo-1603894584373-5ac82b2ae398?auto=format&fit=crop&w=640&q=75", true });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1640625314547-aee9a7696589?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1789991184293-224a84e41900?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1668236543090-82eba5ee5976?auto=format&fit=crop&w=640&q=75", true });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "IsBestseller" },
                values: new object[] { "Spicy red chutney inside", "https://images.unsplash.com/photo-1694849789325-914b71ab4075?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1589301760014-d929f3979dbc?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1587955245893-389f2215c6eb?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "ImageUrl", "IsBestseller" },
                values: new object[] { "Classic cheese and tomato", "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?auto=format&fit=crop&w=640&q=75", true });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1619535860434-ba1d8fa12536?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ImageUrl", "IsBestseller" },
                values: new object[] { "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&w=640&q=75", false });

            migrationBuilder.UpdateData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CostForTwo", "CreatedAt", "Description", "ImageUrl" },
                values: new object[] { 600m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dal makhani, butter chicken and tandoori breads, Punjabi dhaba style.", "https://images.unsplash.com/photo-1603894584373-5ac82b2ae398?auto=format&fit=crop&w=640&q=75" });

            migrationBuilder.UpdateData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CostForTwo", "CreatedAt", "Description", "ImageUrl" },
                values: new object[] { 350m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Crispy dosas, soft idlis and filter coffee.", "https://images.unsplash.com/photo-1668236543090-82eba5ee5976?auto=format&fit=crop&w=640&q=75" });

            migrationBuilder.UpdateData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CostForTwo", "CreatedAt", "Description", "ImageUrl" },
                values: new object[] { 500m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hand tossed pizzas, garlic bread and shakes.", "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=640&q=75" });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "Id", "Area", "CostForTwo", "CreatedAt", "Cuisine", "DeliveryTimeMins", "Description", "ImageUrl", "IsOpen", "Name", "Rating" },
                values: new object[,]
                {
                    { 4, "Connaught Place", 700m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Biryani, Mughlai", 40, "Slow cooked dum biryani and kebabs.", "https://images.unsplash.com/photo-1631515243349-e0cb75fb8d3a?auto=format&fit=crop&w=640&q=75", true, "Biryani Blues", 4.4m },
                    { 5, "Saket", 450m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chinese", 30, "Noodles, fried rice and momos, Indo-Chinese style.", "https://images.unsplash.com/photo-1789990661701-ae2fa303021f?auto=format&fit=crop&w=640&q=75", true, "Wok Express", 4.0m }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsAvailable", "IsBestseller", "IsVeg", "Name", "Price", "RestaurantId" },
                values: new object[,]
                {
                    { 14, "Biryani", "Served with raita and salan", "https://images.unsplash.com/photo-1589302168068-964664d93dc0?auto=format&fit=crop&w=640&q=75", true, true, false, "Chicken Dum Biryani", 320m, 4 },
                    { 15, "Biryani", null, "https://images.unsplash.com/photo-1563379091339-03b21ab4a4f8?auto=format&fit=crop&w=640&q=75", true, false, true, "Veg Dum Biryani", 260m, 4 },
                    { 16, "Starters", null, "https://images.unsplash.com/photo-1599487488170-d11ec9c172f0?auto=format&fit=crop&w=640&q=75", true, false, false, "Seekh Kebab", 280m, 4 },
                    { 17, "Desserts", null, "https://images.unsplash.com/photo-1695568181440-aca4dac18650?auto=format&fit=crop&w=640&q=75", true, false, true, "Phirni", 110m, 4 },
                    { 18, "Noodles", null, "https://images.unsplash.com/photo-1789990662414-f607ba6405f3?auto=format&fit=crop&w=640&q=75", true, true, true, "Veg Hakka Noodles", 180m, 5 },
                    { 19, "Starters", null, "https://images.unsplash.com/photo-1710508774177-7ac2f3492675?auto=format&fit=crop&w=640&q=75", true, false, false, "Chilli Chicken", 260m, 5 },
                    { 20, "Starters", "8 pieces, steamed", "https://images.unsplash.com/photo-1534422298391-e4f8c172dddb?auto=format&fit=crop&w=640&q=75", true, false, true, "Veg Momos", 140m, 5 },
                    { 21, "Rice", null, "https://images.unsplash.com/photo-1603133872878-684f208fb84b?auto=format&fit=crop&w=640&q=75", true, false, false, "Egg Fried Rice", 190m, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "CostForTwo",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "IsBestseller",
                table: "MenuItems");

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: null);
        }
    }
}
