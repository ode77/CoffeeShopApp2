using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Models;
using CoffeeShopApp2.Services;
using System.Collections.ObjectModel;

namespace CoffeeShopApp2.ViewModels
{
    public partial class CartViewModel : ObservableObject
    {
        private readonly CartService _cartService;

        public CartViewModel(CartService cartService)
        {
            _cartService = cartService;
        }

        public ObservableCollection<CartItem> CartItems => _cartService.CartItems;
        public decimal TotalAmount => _cartService.TotalAmount;

        public void OnAppearing()
        {
            _cartService.PropertyChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalAmount));
            };
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
        }

        [RelayCommand]
        private void IncreaseQuantity(CartItem cartItem)
        {
            _cartService.UpdateQuantity(cartItem, cartItem.Quantity + 1);
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
        }

        [RelayCommand]
        private void DecreaseQuantity(CartItem cartItem)
        {
            _cartService.UpdateQuantity(cartItem, cartItem.Quantity - 1);
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
        }

        [RelayCommand]
        private async Task RemoveItem(CartItem cartItem)
        {
            bool answer = await Shell.Current.DisplayAlert("Remove Item", 
                $"Remove {cartItem.MenuItem.Name} from cart?", "Yes", "No");
            
            if (answer)
            {
                _cartService.RemoveFromCart(cartItem);
                OnPropertyChanged(nameof(CartItems));
                OnPropertyChanged(nameof(TotalAmount));
            }
        }

        [RelayCommand]
        private async Task Checkout()
        {
            if (!CartItems.Any())
            {
                await Shell.Current.DisplayAlert("Empty Cart", "Please add items to cart before checkout", "OK");
                return;
            }

            await Shell.Current.GoToAsync("CheckoutPage");
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
