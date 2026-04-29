using CommunityToolkit.Mvvm.ComponentModel;
using CoffeeShopApp2.Models;
using System.Collections.ObjectModel;
using MenuItemModel = CoffeeShopApp2.Models.MenuItem;

namespace CoffeeShopApp2.Services
{
    public class CartService : ObservableObject
    {
        private ObservableCollection<CartItem> _cartItems = new();

        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set => SetProperty(ref _cartItems, value);
        }

        public decimal TotalAmount => CartItems.Sum(item => item.TotalPrice);
        public int TotalItemCount => CartItems.Sum(item => item.Quantity);

        public void AddToCart(MenuItemModel menuItem, int quantity = 1)
        {
            var existingItem = CartItems.FirstOrDefault(c => c.MenuItem.Id == menuItem.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                CartItems.Add(new CartItem { MenuItem = menuItem, Quantity = quantity });
            }
            OnPropertyChanged(nameof(TotalAmount));
            OnPropertyChanged(nameof(TotalItemCount));
        }

        public void RemoveFromCart(CartItem cartItem)
        {
            CartItems.Remove(cartItem);
            OnPropertyChanged(nameof(TotalAmount));
            OnPropertyChanged(nameof(TotalItemCount));
        }

        public void UpdateQuantity(CartItem cartItem, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                RemoveFromCart(cartItem);
            }
            else
            {
                cartItem.Quantity = newQuantity;
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(TotalItemCount));
            }
        }

        public void ClearCart()
        {
            CartItems.Clear();
            OnPropertyChanged(nameof(TotalAmount));
            OnPropertyChanged(nameof(TotalItemCount));
        }

        public string GenerateOrderNumber()
        {
            return $"ORD{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
