using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Models;
using CoffeeShopApp2.Services;
using System.Text;

namespace CoffeeShopApp2.ViewModels
{
    public partial class CheckoutViewModel : ObservableObject
    {
        private readonly CartService _cartService;
        private readonly DatabaseService _databaseService;
        private readonly PreferencesService _preferencesService;

        public CheckoutViewModel(CartService cartService, DatabaseService databaseService, PreferencesService preferencesService)
        {
            _cartService = cartService;
            _databaseService = databaseService;
            _preferencesService = preferencesService;
        }

        [ObservableProperty]
        private string customerName = "SHEYI ODELEYE";

        [ObservableProperty]
        private string phoneNumber = "0852341386";

        [ObservableProperty]
        private string orderNumber = string.Empty;

        [ObservableProperty]
        private string orderSummary = string.Empty;

        [ObservableProperty]
        private decimal totalAmount;

        public void OnAppearing()
        {
            CustomerName = _preferencesService.GetCustomerName();
            PhoneNumber = _preferencesService.GetPhoneNumber();

            OrderNumber = _cartService.GenerateOrderNumber();
            TotalAmount = _cartService.TotalAmount;
            GenerateOrderSummary();
        }

        private void GenerateOrderSummary()
        {
            var sb = new StringBuilder();
            foreach (var item in _cartService.CartItems)
            {
                sb.AppendLine($"{item.Quantity}x {item.MenuItem.Name} - ${item.TotalPrice:F2}");
            }
            OrderSummary = sb.ToString();
        }

        [RelayCommand]
        private async Task ConfirmOrder()
        {
            var orderItems = string.Join("; ", _cartService.CartItems.Select(c => 
                $"{c.Quantity}x {c.MenuItem.Name} (${c.TotalPrice:F2})"));

            var order = new Order
            {
                OrderNumber = OrderNumber,
                OrderDate = DateTime.Now,
                CustomerName = CustomerName,
                PhoneNumber = PhoneNumber,
                TotalAmount = TotalAmount,
                OrderItems = orderItems
            };

            await _databaseService.SaveOrderAsync(order);

            await Shell.Current.DisplayAlert("Order Confirmed", 
                $"Order {OrderNumber} has been placed successfully!", "OK");

            _cartService.ClearCart();
            await Shell.Current.GoToAsync("//MainPage");
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
