using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodOrdering.RestaurantService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cuisine = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Area = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(2,1)", precision: 2, scale: 1, nullable: false),
                    DeliveryTimeMins = table.Column<int>(type: "int", nullable: false),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IsVeg = table.Column<bool>(type: "bit", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuItems_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "Id", "Area", "Cuisine", "DeliveryTimeMins", "IsOpen", "Name", "Rating" },
                values: new object[,]
                {
                    { 1, "Karol Bagh", "North Indian", 35, true, "Punjabi Tadka", 4.3m },
                    { 2, "Lajpat Nagar", "South Indian", 25, true, "Dosa Corner", 4.1m },
                    { 3, "Rajouri Garden", "Italian, Fast Food", 30, true, "Pizza Stop", 3.9m }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "Description", "IsAvailable", "IsVeg", "Name", "Price", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "Main Course", "Slow cooked black dal with butter and cream", true, true, "Dal Makhani", 240m, 1 },
                    { 2, "Main Course", null, true, true, "Paneer Butter Masala", 280m, 1 },
                    { 3, "Main Course", null, true, false, "Butter Chicken", 340m, 1 },
                    { 4, "Breads", null, true, true, "Butter Naan", 50m, 1 },
                    { 5, "Rice", null, true, true, "Jeera Rice", 150m, 1 },
                    { 6, "Dosa", "Served with sambhar and chutney", true, true, "Masala Dosa", 140m, 2 },
                    { 7, "Dosa", null, true, true, "Mysore Masala Dosa", 160m, 2 },
                    { 8, "Breakfast", null, true, true, "Idli Sambhar", 90m, 2 },
                    { 9, "Beverages", null, true, true, "Filter Coffee", 60m, 2 },
                    { 10, "Pizza", null, true, true, "Margherita Pizza", 249m, 3 },
                    { 11, "Pizza", null, true, false, "Chicken Tikka Pizza", 349m, 3 },
                    { 12, "Sides", null, true, true, "Garlic Bread", 129m, 3 },
                    { 13, "Beverages", null, true, true, "Cold Coffee", 99m, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_RestaurantId",
                table: "MenuItems",
                column: "RestaurantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Restaurants");
        }
    }
}
