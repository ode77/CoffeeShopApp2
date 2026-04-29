using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Models;
using CoffeeShopApp2.Services;
using System.Collections.ObjectModel;
using MenuItemModel = CoffeeShopApp2.Models.MenuItem;

namespace CoffeeShopApp2.ViewModels
{
    public class MenuItemDisplay : ObservableObject
    {
        private readonly CategoryViewModel _parent;

        public MenuItemDisplay(MenuItemModel menuItem, CategoryViewModel parent)
        {
            MenuItem = menuItem;
            _parent = parent;
        }

        public MenuItemModel MenuItem { get; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }
    }

    [QueryProperty(nameof(Category), "category")]
    public partial class CategoryViewModel : ObservableObject
    {
        private readonly MenuService _menuService;
        private readonly CartService _cartService;

        public CategoryViewModel(MenuService menuService, CartService cartService)
        {
            _menuService = menuService;
            _cartService = cartService;
        }

        [ObservableProperty]
        private string category = string.Empty;

        public ObservableCollection<MenuItemDisplay> MenuItemsDisplay { get; set; } = new();

        partial void OnCategoryChanged(string value)
        {
            LoadMenuItems();
        }

        private void LoadMenuItems()
        {
            var items = _menuService.GetMenuItemsByCategory(Category);
            MenuItemsDisplay.Clear();
            foreach (var item in items)
            {
                MenuItemsDisplay.Add(new MenuItemDisplay(item, this));
            }
        }

        [RelayCommand]
        private void IncreaseQuantity(MenuItemDisplay item)
        {
            item.Quantity++;
        }

        [RelayCommand]
        private void DecreaseQuantity(MenuItemDisplay item)
        {
            if (item.Quantity > 0)
            {
                item.Quantity--;
            }
        }

        [RelayCommand]
        private async Task AddToCart(MenuItemDisplay item)
        {
            if (item.Quantity > 0)
            {
                _cartService.AddToCart(item.MenuItem, item.Quantity);
                await Shell.Current.DisplayAlert("Success", $"Added {item.Quantity} x {item.MenuItem.Name} to cart", "OK");
                item.Quantity = 0;
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Please select a quantity first", "OK");
            }
        }

        [RelayCommand]
        private async Task ViewCart()
        {
            await Shell.Current.GoToAsync("CartPage");
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
