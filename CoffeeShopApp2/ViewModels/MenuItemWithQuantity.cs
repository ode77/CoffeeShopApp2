using CoffeeShopApp2.Models;
using MenuItemModel = CoffeeShopApp2.Models.MenuItem;

namespace CoffeeShopApp2.ViewModels
{
    public class MenuItemWithQuantity
    {
        public MenuItemModel MenuItem { get; set; } = null!;
        public int Quantity { get; set; }
    }
}
