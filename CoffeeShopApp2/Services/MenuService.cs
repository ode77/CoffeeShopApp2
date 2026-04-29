using CoffeeShopApp2.Models;
using MenuItemModel = CoffeeShopApp2.Models.MenuItem;

namespace CoffeeShopApp2.Services
{
    public class MenuService
    {
        public List<MenuItemModel> GetAllMenuItems()
        {
            return new List<MenuItemModel>
            {
                new MenuItemModel { Id = 1, Name = "Espresso", Category = "Hot drinks", Price = 3.50m, Description = "Strong black coffee", ImageUrl = "coffee.png" },
                new MenuItemModel { Id = 2, Name = "Cappuccino", Category = "Hot drinks", Price = 4.50m, Description = "Coffee with steamed milk foam", ImageUrl = "coffee.png" },
                new MenuItemModel { Id = 3, Name = "Latte", Category = "Hot drinks", Price = 4.00m, Description = "Coffee with steamed milk", ImageUrl = "coffee.png" },
                new MenuItemModel { Id = 4, Name = "Americano", Category = "Hot drinks", Price = 3.75m, Description = "Espresso with hot water", ImageUrl = "coffee.png" },
                new MenuItemModel { Id = 5, Name = "Hot Chocolate", Category = "Hot drinks", Price = 4.25m, Description = "Rich chocolate drink", ImageUrl = "coffee.png" },
                new MenuItemModel { Id = 6, Name = "Tea", Category = "Hot drinks", Price = 2.50m, Description = "Various tea options", ImageUrl = "coffee.png" },

                new MenuItemModel { Id = 7, Name = "Croissant", Category = "Food", Price = 3.00m, Description = "Buttery pastry", ImageUrl = "food.png" },
                new MenuItemModel { Id = 8, Name = "Muffin", Category = "Food", Price = 3.50m, Description = "Fresh baked muffin", ImageUrl = "food.png" },
                new MenuItemModel { Id = 9, Name = "Sandwich", Category = "Food", Price = 6.50m, Description = "Fresh deli sandwich", ImageUrl = "food.png" },
                new MenuItemModel { Id = 10, Name = "Bagel", Category = "Food", Price = 4.00m, Description = "Toasted bagel with spread", ImageUrl = "food.png" },
                new MenuItemModel { Id = 11, Name = "Cookie", Category = "Food", Price = 2.50m, Description = "Homemade cookie", ImageUrl = "food.png" },
                new MenuItemModel { Id = 12, Name = "Cake Slice", Category = "Food", Price = 5.00m, Description = "Fresh cake slice", ImageUrl = "food.png" },

                new MenuItemModel { Id = 13, Name = "Water", Category = "Cold drinks", Price = 1.50m, Description = "Bottled water", ImageUrl = "bottle.png" },
                new MenuItemModel { Id = 14, Name = "Orange Juice", Category = "Cold drinks", Price = 3.50m, Description = "Fresh orange juice", ImageUrl = "bottle.png" },
                new MenuItemModel { Id = 15, Name = "Cola", Category = "Cold drinks", Price = 2.50m, Description = "Canned cola", ImageUrl = "bottle.png" },
                new MenuItemModel { Id = 16, Name = "Lemonade", Category = "Cold drinks", Price = 3.00m, Description = "Fresh lemonade", ImageUrl = "bottle.png" },
                new MenuItemModel { Id = 17, Name = "Iced Coffee", Category = "Cold drinks", Price = 4.50m, Description = "Cold brewed coffee", ImageUrl = "bottle.png" },
                new MenuItemModel { Id = 18, Name = "Sparkling Water", Category = "Cold drinks", Price = 2.00m, Description = "Carbonated water", ImageUrl = "bottle.png" }
            };
        }

        public List<MenuItemModel> GetMenuItemsByCategory(string category)
        {
            return GetAllMenuItems().Where(m => m.Category == category).ToList();
        }

        public List<string> GetCategories()
        {
            return new List<string> { "Hot drinks", "Food", "Cold drinks" };
        }
    }
}
