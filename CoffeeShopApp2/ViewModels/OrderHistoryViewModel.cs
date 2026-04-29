using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Models;
using CoffeeShopApp2.Services;
using System.Collections.ObjectModel;

namespace CoffeeShopApp2.ViewModels
{
    public partial class OrderHistoryViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        public OrderHistoryViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [ObservableProperty]
        private ObservableCollection<Order> orders = new();

        [ObservableProperty]
        private bool isLoading = false;

        public async Task LoadOrdersAsync()
        {
            IsLoading = true;
            var todaysOrders = await _databaseService.GetTodaysOrdersAsync();
            Orders = new ObservableCollection<Order>(todaysOrders);
            IsLoading = false;
        }

        [RelayCommand]
        private async Task ViewOrderDetails(Order order)
        {
            await Shell.Current.DisplayAlert(
                $"Order {order.OrderNumber}",
                $"Customer: {order.CustomerName}\n" +
                $"Phone: {order.PhoneNumber}\n" +
                $"Date: {order.OrderDate:g}\n" +
                $"Total: ${order.TotalAmount:F2}\n\n" +
                $"Items:\n{order.OrderItems}",
                "OK");
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task Refresh()
        {
            await LoadOrdersAsync();
        }
    }
}
