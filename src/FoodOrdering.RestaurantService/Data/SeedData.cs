using FoodOrdering.RestaurantService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.RestaurantService.Data;

// a few restaurants so the app has something to show on first run.
// admin can change photos from the admin panel
public static class SeedData
{
    // free photos from Unsplash (unsplash.com/license)
    private static string Photo(string id) => $"https://images.unsplash.com/photo-{id}?auto=format&fit=crop&w=640&q=75";

    private static readonly DateTime Created = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>().HasData(
            new Restaurant { Id = 1, Name = "Punjabi Tadka", ImageUrl = Photo("1603894584373-5ac82b2ae398"), Cuisine = "North Indian", Area = "Karol Bagh", Rating = 4.3m, DeliveryTimeMins = 35, CostForTwo = 600, CreatedAt = Created, Description = "Dal makhani, butter chicken and tandoori breads, Punjabi dhaba style." },
            new Restaurant { Id = 2, Name = "Dosa Corner", ImageUrl = Photo("1668236543090-82eba5ee5976"), Cuisine = "South Indian", Area = "Lajpat Nagar", Rating = 4.1m, DeliveryTimeMins = 25, CostForTwo = 350, CreatedAt = Created, Description = "Crispy dosas, soft idlis and filter coffee." },
            new Restaurant { Id = 3, Name = "Pizza Stop", ImageUrl = Photo("1513104890138-7c749659a591"), Cuisine = "Italian, Fast Food", Area = "Rajouri Garden", Rating = 3.9m, DeliveryTimeMins = 30, CostForTwo = 500, CreatedAt = Created, Description = "Hand tossed pizzas, garlic bread and shakes." },
            new Restaurant { Id = 4, Name = "Biryani Blues", ImageUrl = Photo("1631515243349-e0cb75fb8d3a"), Cuisine = "Biryani, Mughlai", Area = "Connaught Place", Rating = 4.4m, DeliveryTimeMins = 40, CostForTwo = 700, CreatedAt = Created, Description = "Slow cooked dum biryani and kebabs." },
            new Restaurant { Id = 5, Name = "Wok Express", ImageUrl = Photo("1789990661701-ae2fa303021f"), Cuisine = "Chinese", Area = "Saket", Rating = 4.0m, DeliveryTimeMins = 30, CostForTwo = 450, CreatedAt = Created, Description = "Noodles, fried rice and momos, Indo-Chinese style." });

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, RestaurantId = 1, Name = "Dal Makhani", ImageUrl = Photo("1789983665266-f1a6ea13b311"), Category = "Main Course", Price = 240, IsVeg = true, IsBestseller = true, Description = "Slow cooked black dal with butter and cream" },
            new MenuItem { Id = 2, RestaurantId = 1, Name = "Paneer Butter Masala", ImageUrl = Photo("1631452180519-c014fe946bc7"), Category = "Main Course", Price = 280, IsVeg = true, Description = "Cottage cheese in a rich tomato gravy" },
            new MenuItem { Id = 3, RestaurantId = 1, Name = "Butter Chicken", ImageUrl = Photo("1603894584373-5ac82b2ae398"), Category = "Main Course", Price = 340, IsVeg = false, IsBestseller = true, Description = "Tandoori chicken in creamy makhani gravy" },
            new MenuItem { Id = 4, RestaurantId = 1, Name = "Butter Naan", ImageUrl = Photo("1640625314547-aee9a7696589"), Category = "Breads", Price = 50, IsVeg = true },
            new MenuItem { Id = 5, RestaurantId = 1, Name = "Jeera Rice", ImageUrl = Photo("1789991184293-224a84e41900"), Category = "Rice", Price = 150, IsVeg = true },

            new MenuItem { Id = 6, RestaurantId = 2, Name = "Masala Dosa", ImageUrl = Photo("1668236543090-82eba5ee5976"), Category = "Dosa", Price = 140, IsVeg = true, IsBestseller = true, Description = "Served with sambhar and chutney" },
            new MenuItem { Id = 7, RestaurantId = 2, Name = "Mysore Masala Dosa", ImageUrl = Photo("1694849789325-914b71ab4075"), Category = "Dosa", Price = 160, IsVeg = true, Description = "Spicy red chutney inside" },
            new MenuItem { Id = 8, RestaurantId = 2, Name = "Idli Sambhar", ImageUrl = Photo("1589301760014-d929f3979dbc"), Category = "Breakfast", Price = 90, IsVeg = true },
            new MenuItem { Id = 9, RestaurantId = 2, Name = "Filter Coffee", ImageUrl = Photo("1587955245893-389f2215c6eb"), Category = "Beverages", Price = 60, IsVeg = true },

            new MenuItem { Id = 10, RestaurantId = 3, Name = "Margherita Pizza", ImageUrl = Photo("1574071318508-1cdbab80d002"), Category = "Pizza", Price = 249, IsVeg = true, IsBestseller = true, Description = "Classic cheese and tomato" },
            new MenuItem { Id = 11, RestaurantId = 3, Name = "Chicken Tikka Pizza", ImageUrl = Photo("1565299624946-b28f40a0ae38"), Category = "Pizza", Price = 349, IsVeg = false },
            new MenuItem { Id = 12, RestaurantId = 3, Name = "Garlic Bread", ImageUrl = Photo("1619535860434-ba1d8fa12536"), Category = "Sides", Price = 129, IsVeg = true },
            new MenuItem { Id = 13, RestaurantId = 3, Name = "Cold Coffee", ImageUrl = Photo("1461023058943-07fcbe16d735"), Category = "Beverages", Price = 99, IsVeg = true },

            new MenuItem { Id = 14, RestaurantId = 4, Name = "Chicken Dum Biryani", ImageUrl = Photo("1589302168068-964664d93dc0"), Category = "Biryani", Price = 320, IsVeg = false, IsBestseller = true, Description = "Served with raita and salan" },
            new MenuItem { Id = 15, RestaurantId = 4, Name = "Veg Dum Biryani", ImageUrl = Photo("1563379091339-03b21ab4a4f8"), Category = "Biryani", Price = 260, IsVeg = true },
            new MenuItem { Id = 16, RestaurantId = 4, Name = "Seekh Kebab", ImageUrl = Photo("1599487488170-d11ec9c172f0"), Category = "Starters", Price = 280, IsVeg = false },
            new MenuItem { Id = 17, RestaurantId = 4, Name = "Phirni", ImageUrl = Photo("1695568181440-aca4dac18650"), Category = "Desserts", Price = 110, IsVeg = true },

            new MenuItem { Id = 18, RestaurantId = 5, Name = "Veg Hakka Noodles", ImageUrl = Photo("1789990662414-f607ba6405f3"), Category = "Noodles", Price = 180, IsVeg = true, IsBestseller = true },
            new MenuItem { Id = 19, RestaurantId = 5, Name = "Chilli Chicken", ImageUrl = Photo("1710508774177-7ac2f3492675"), Category = "Starters", Price = 260, IsVeg = false },
            new MenuItem { Id = 20, RestaurantId = 5, Name = "Veg Momos", ImageUrl = Photo("1534422298391-e4f8c172dddb"), Category = "Starters", Price = 140, IsVeg = true, Description = "8 pieces, steamed" },
            new MenuItem { Id = 21, RestaurantId = 5, Name = "Egg Fried Rice", ImageUrl = Photo("1603133872878-684f208fb84b"), Category = "Rice", Price = 190, IsVeg = false });
    }
}
