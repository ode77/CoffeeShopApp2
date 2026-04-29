using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Services;

namespace CoffeeShopApp2.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly CartService _cartService;
        private readonly PreferencesService _preferencesService;

        public MainViewModel(CartService cartService, PreferencesService preferencesService)
        {
            _cartService = cartService;
            _preferencesService = preferencesService;
        }

        [ObservableProperty]
        private string customerName = string.Empty;

        public int CartItemCount => _cartService.TotalItemCount;

        public void OnAppearing()
        {
            CustomerName = _preferencesService.GetCustomerName();

            _cartService.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_cartService.TotalItemCount))
                {
                    OnPropertyChanged(nameof(CartItemCount));
                }
            };
        }

        [RelayCommand]
        private async Task NavigateToCategory(string category)
        {
            await Shell.Current.GoToAsync($"CategoryPage?category={category}");
        }

        [RelayCommand]
        private async Task NavigateToCart()
        {
            await Shell.Current.GoToAsync("CartPage");
        }

        [RelayCommand]
        private async Task NavigateToOrderHistory()
        {
            await Shell.Current.GoToAsync("OrderHistoryPage");
        }
    }
}
